using System.IO.Ports;
using System.Runtime.ExceptionServices;
using System.Text;
using ComCore.Configuration;
using ComCore.Enums;
using ComCore.Interfaces;
using ComCore.Models;

namespace ComCore.Services;

public sealed class ComPortService : IComPortService
{
    //  ----------------------------------------------------------------------------------------
    private bool _isDispatchingStateChanges;
    private readonly object _stateLock = new();
    private readonly object _stateNotificationLock = new();
    private readonly object _receiveProcessingLock = new();
    private readonly object _receiveBufferLock = new();
    private long _receiveIdleGeneration;
    private readonly ComPortSettings _settings;
    private readonly SerialPort _serialPort;
    private readonly SemaphoreSlim _lifecycleLock = new(1, 1);
    private readonly Queue<ComConnectionStateChangedEventArgs> _pendingStateChanges = [];
    private readonly List<byte> _receiveBuffer = [];
    private CancellationTokenSource? _portMonitorCts;
    private Task? _portMonitorTask;
    private static readonly TimeSpan PortMonitorInterval = TimeSpan.FromSeconds(2);
    private ComConnectionState _state = ComConnectionState.Closed;
    private bool _disposed;


    //  ----------------------------------------------------------------------------------------
    public string ConnectionId { get; }
    public string PortName => _settings.PortName;
    public ComConnectionState State { get
        {
            lock (_stateLock) return _state;
        }}
    public event EventHandler<ComDataReceivedEventArgs>? DataReceived;
    public event EventHandler<ComMessageReceivedEventArgs>? MessageReceived;
    public event EventHandler<ComConnectionStateChangedEventArgs>? StateChanged;
    public event EventHandler<ComErrorEventArgs>? ErrorOccurred;


    //  ----------------------------------------------------------------------------------------
    private void SetState(ComConnectionState newState)
    {
        lock (_stateLock)
        {
            if (_state == newState)
                return;

            ComConnectionState previousState = _state;
            _state = newState;

            ComConnectionStateChangedEventArgs eventArgs = new(previousState, newState);
            lock (_stateNotificationLock)
            {
                _pendingStateChanges.Enqueue(eventArgs);
            }
        }
    }

    private void RaiseStateChanged()
    {
        lock (_stateNotificationLock)
        {
            if (_isDispatchingStateChanges || _pendingStateChanges.Count == 0)
            {
                return;
            }
            _isDispatchingStateChanges = true;
        }

        while (true)
        {
            ComConnectionStateChangedEventArgs? nextEvent;
            lock (_stateNotificationLock)
            {
                if (_pendingStateChanges.Count == 0)
                {
                    _isDispatchingStateChanges = false;
                    return;
                }
                nextEvent = _pendingStateChanges.Dequeue();
            }

            Delegate[] handlers = StateChanged?.GetInvocationList() ?? [];
            foreach (Delegate subscriber in handlers)
            {
                if (subscriber is not EventHandler<ComConnectionStateChangedEventArgs> handler)
                    continue;

                try
                {
                    handler(this, nextEvent);
                }
                catch
                {
                    // Prevent subscriber exceptions from interrupting
                    // state notification delivery.
                }
            }
        }
    }

    private void SerialPort_DataReceived(object sender, SerialDataReceivedEventArgs e)
    {
        try
        {
            lock (_receiveProcessingLock)
            {
                byte[]? receivedData = null;
                List<byte[]> messages = [];
                bool overflowDetected = false;

                _lifecycleLock.Wait();

                try
                {
                    if (_disposed || !_serialPort.IsOpen)
                        return;

                    int bytesToRead = _serialPort.BytesToRead;

                    if (bytesToRead <= 0)
                        return;

                    byte[] buffer = new byte[bytesToRead];
                    int bytesRead = _serialPort.Read(buffer, 0, buffer.Length);

                    if (bytesRead <= 0)
                        return;

                    if (bytesRead != buffer.Length)
                        Array.Resize(ref buffer, bytesRead);

                    receivedData = buffer;
                    messages = ExtractCompleteMessages(receivedData, out overflowDetected);
                }
                finally
                {
                    _lifecycleLock.Release();
                }

                if (receivedData is null)
                    return;

                RaiseDataReceived(receivedData);

                if (_settings.ReceiveTerminator == ComTerminator.None)
                {
                    ScheduleReceiveIdleTimeout();
                }

                foreach (byte[] message in messages)
                {
                    RaiseMessageReceived(message);
                }

                if (overflowDetected)
                {
                    RaiseError(new InvalidDataException(
                        $"One or more received messages exceeded the maximum size of " +
                        $"{_settings.MaxReceiveMessageSize} bytes. Oversized data was discarded."));
                }
            }
        }
        catch (Exception ex)
        {
            RaiseError(ex);
        }
    }

    private void RaiseError(Exception exception)
    {
        Delegate[] handlers = ErrorOccurred?.GetInvocationList() ?? [];

        foreach (Delegate subscriber in handlers)
        {
            if (subscriber is not EventHandler<ComErrorEventArgs> handler)
                continue;

            try
            {
                handler(this, new ComErrorEventArgs(exception));
            }
            catch
            {
                // Prevent subscriber exceptions from interrupting error notification.
            }
        }
    }

    private void RaiseDataReceived(byte[] data)
    {
        ComDataReceivedEventArgs eventArgs = new(data);
        Delegate[] handlers = DataReceived?.GetInvocationList() ?? [];

        foreach (Delegate subscriber in handlers)
        {
            if (subscriber is not EventHandler<ComDataReceivedEventArgs> handler)
                continue;

            try
            {
                handler(this, eventArgs);
            }
            catch (Exception ex)
            {
                RaiseError(ex);
            }
        }
    }

    private void RaiseMessageReceived(byte[] data)
    {
        ComMessageReceivedEventArgs eventArgs = new(data);
        Delegate[] handlers = MessageReceived?.GetInvocationList() ?? [];

        foreach (Delegate subscriber in handlers)
        {
            if (subscriber is not EventHandler<ComMessageReceivedEventArgs> handler)
                continue;

            try
            {
                handler(this, eventArgs);
            }
            catch (Exception ex)
            {
                RaiseError(ex);
            }
        }
    }

    private static byte[] GetTerminatorBytes(ComTerminator terminator)
    {
        return terminator switch
        {
            ComTerminator.None => [],
            ComTerminator.CR => [0x0D],
            ComTerminator.LF => [0x0A],
            ComTerminator.CRLF => [0x0D, 0x0A],
            _ => throw new ArgumentOutOfRangeException(nameof(terminator))
        };
    }
    
    private List<byte[]> ExtractCompleteMessages(byte[] receivedData, out bool overflowDetected)
    {
        List<byte[]> messages = [];
        byte[] terminator = GetTerminatorBytes(_settings.ReceiveTerminator);        
        overflowDetected = false;

        if (terminator.Length == 0)
        {
            lock (_receiveBufferLock)
            {
                _receiveBuffer.AddRange(receivedData);

                if (_receiveBuffer.Count > _settings.MaxReceiveMessageSize)
                {
                    _receiveBuffer.Clear();
                    overflowDetected = true;
                }
            }

            return messages;
        }

        lock (_receiveBufferLock)
        {
            _receiveBuffer.AddRange(receivedData);

            while (true)
            {
                int terminatorIndex = -1;

                for (int i = 0; i <= _receiveBuffer.Count - terminator.Length; i++)
                {
                    bool match = true;

                    for (int j = 0; j < terminator.Length; j++)
                    {
                        if (_receiveBuffer[i + j] != terminator[j])
                        {
                            match = false;
                            break;
                        }
                    }

                    if (match)
                    {
                        terminatorIndex = i;
                        break;
                    }
                }

                if (terminatorIndex < 0)
                    break;

                if (terminatorIndex > _settings.MaxReceiveMessageSize)
                {
                    overflowDetected = true;
                    _receiveBuffer.RemoveRange(0, terminatorIndex + terminator.Length);
                    continue;
                }

                byte[] message = [.. _receiveBuffer.GetRange(0, terminatorIndex)];
                messages.Add(message);

                _receiveBuffer.RemoveRange(0, terminatorIndex + terminator.Length);
            }

            // Check the remaining incomplete message.
            // Allow room for a partially received terminator.
            if (_receiveBuffer.Count > _settings.MaxReceiveMessageSize + terminator.Length - 1)
            {
                _receiveBuffer.Clear();
                overflowDetected = true;
            }
        }

        return messages;
    }

    private void RaiseBufferedMessage()
    {
        byte[]? message = null;

        lock (_receiveBufferLock)
        {
            if (_receiveBuffer.Count == 0)
                return;

            message = [.. _receiveBuffer];
            _receiveBuffer.Clear();
        }

        RaiseMessageReceived(message);
    }

    private void ScheduleReceiveIdleTimeout()
    {
        long generation = Interlocked.Increment(ref _receiveIdleGeneration);

        _ = Task.Run(async () =>
        {
            try
            {
                await Task.Delay(_settings.ReceiveIdleTimeout);

                lock (_receiveProcessingLock)
                {
                    if (generation != Interlocked.Read(ref _receiveIdleGeneration))
                    {
                        return;
                    }

                    _lifecycleLock.Wait();

                    try
                    {
                        if (_disposed || !_serialPort.IsOpen)
                            return;

                        if (generation != Interlocked.Read(ref _receiveIdleGeneration))
                        {
                            return;
                        }

                        RaiseBufferedMessage();
                    }
                    finally
                    {
                        _lifecycleLock.Release();
                    }
                }
            }
            catch (Exception ex)
            {
                RaiseError(ex);
            }
        });
    }

    private void CancelReceiveIdleTimeout()
    {
        Interlocked.Increment(ref _receiveIdleGeneration);
    }

    //  ----------------------------------------------------------------------------------------
    private void StartPortMonitor()
    {
        if (_portMonitorTask is { IsCompleted: false })
        {
            // The previous monitor may still be finishing after disconnection.
            CancellationTokenSource? previousCts = _portMonitorCts;
            Task? previousTask = _portMonitorTask;

            _portMonitorCts = null;
            _portMonitorTask = null;

            if (previousCts is not null)
            {
                previousCts.Cancel();
                _ = DisposePortMonitorAsync(previousCts, previousTask);
            }
        }
        else
        {
            _portMonitorCts?.Dispose();
        }

        _portMonitorCts = new CancellationTokenSource();
        _portMonitorTask = MonitorPortAvailabilityAsync(_portMonitorCts.Token);
    }

    private Task? CancelPortMonitor()
    {
        CancellationTokenSource? cts = _portMonitorCts;
        Task? task = _portMonitorTask;

        _portMonitorCts = null;
        _portMonitorTask = null;

        if (cts is null)
            return null;

        cts.Cancel();

        return DisposePortMonitorAsync(cts, task);
    }

    private static async Task DisposePortMonitorAsync(CancellationTokenSource cts, Task? task)
    {
        try
        {
            if (task is not null)
                await task;
        }
        finally
        {
            cts.Dispose();
        }
    }

    private async Task MonitorPortAvailabilityAsync(CancellationToken cancellationToken)
    {
        try
        {
            while (!cancellationToken.IsCancellationRequested)
            {
                await Task.Delay(PortMonitorInterval, cancellationToken);

                bool portAvailable = SerialPort.GetPortNames()
                    .Contains(PortName, StringComparer.OrdinalIgnoreCase);

                if (!portAvailable)
                {
                    bool disconnected =
                        await HandlePortDisconnectionAsync(cancellationToken);

                    if (disconnected)
                        return;
                }
            }
        }
        catch (OperationCanceledException)
            when (cancellationToken.IsCancellationRequested)
        {
            // Monitoring was stopped intentionally.
        }
    }

    private async Task<bool> HandlePortDisconnectionAsync(CancellationToken cancellationToken)
    {
        await _lifecycleLock.WaitAsync(cancellationToken);

        try
        {
            if (_disposed || State != ComConnectionState.Open)
                return true;

            // Confirm that the port is still unavailable.
            if (SerialPort.GetPortNames()
                .Contains(PortName, StringComparer.OrdinalIgnoreCase))
            {
                return false;
            }

            try
            {
                if (_serialPort.IsOpen)
                    _serialPort.Close();
            }
            catch
            {
                // The device may already have been physically disconnected.
            }

            CancelReceiveIdleTimeout();

            lock (_receiveBufferLock)
            {
                _receiveBuffer.Clear();
            }

            SetState(ComConnectionState.Faulted);
        }
        finally
        {
            _lifecycleLock.Release();
        }

        RaiseStateChanged();
        RaiseError(new IOException($"COM port {PortName} was disconnected."));
        return true;
    }


    //  ----------------------------------------------------------------------------------------
    public ComPortService(string connectionId, ComPortSettings settings)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(connectionId);
        ArgumentNullException.ThrowIfNull(settings);

        ConnectionId = connectionId;

        _settings = new ComPortSettings
        {
            PortName = settings.PortName,
            BaudRate = settings.BaudRate,
            DataBits = settings.DataBits,
            Parity = settings.Parity,
            StopBits = settings.StopBits,
            Handshake = settings.Handshake,
            ReadTimeout = settings.ReadTimeout,
            WriteTimeout = settings.WriteTimeout,
            ReceiveIdleTimeout = settings.ReceiveIdleTimeout,
            MaxReceiveMessageSize = settings.MaxReceiveMessageSize,
            Terminator = settings.Terminator,
            ReceiveTerminator = settings.ReceiveTerminator,
            CommunicationMode = settings.CommunicationMode,
            EncodingName = settings.EncodingName
        };

        List<string> errors = ComConfigurationValidator.ValidateSettings(_settings);
        if (errors.Count > 0)
        {
            throw new ArgumentException("Invalid COM port settings: " + string.Join(" ", errors), nameof(settings));
        }

        _serialPort = new SerialPort
        {
            PortName = _settings.PortName,
            BaudRate = _settings.BaudRate,
            DataBits = _settings.DataBits,
            Parity = _settings.Parity,
            StopBits = _settings.StopBits,
            Handshake = _settings.Handshake,
            ReadTimeout = _settings.ReadTimeout,
            WriteTimeout = _settings.WriteTimeout,
            Encoding = Encoding.GetEncoding(_settings.EncodingName)
        };

        _serialPort.DataReceived += SerialPort_DataReceived;
    }

    public async Task OpenAsync(CancellationToken cancellationToken = default)
    {
        Exception? operationError = null;
        await _lifecycleLock.WaitAsync(cancellationToken);

        try
        {
            ObjectDisposedException.ThrowIf(_disposed, this);
            cancellationToken.ThrowIfCancellationRequested();

            if (_serialPort.IsOpen)
                return;

            SetState(ComConnectionState.Opening);

            try
            {
                _serialPort.Open();
                SetState(ComConnectionState.Open);
                StartPortMonitor();
            }
            catch (Exception ex)
            {
                SetState(ComConnectionState.Faulted);
                operationError = ex;
            }
        }
        finally
        {
            _lifecycleLock.Release();
        }

        RaiseStateChanged();

        if (operationError is not null)
        {
            RaiseError(operationError);
            ExceptionDispatchInfo.Capture(operationError).Throw();
        }
    }
    
    public async Task CloseAsync(CancellationToken cancellationToken = default)
    {
        Exception? operationError = null;
        Task? monitorStopTask = null;

        await _lifecycleLock.WaitAsync(cancellationToken);

        try
        {
            ObjectDisposedException.ThrowIf(_disposed, this);
            cancellationToken.ThrowIfCancellationRequested();

            if (!_serialPort.IsOpen)
            {
                if (_state != ComConnectionState.Faulted)
                    SetState(ComConnectionState.Closed);
            }
            else
            {
                SetState(ComConnectionState.Closing);

                try
                {
                    _serialPort.Close();

                    SetState(ComConnectionState.Closed);
                }
                catch (Exception ex)
                {
                    SetState(ComConnectionState.Faulted);
                    operationError = ex;
                }
            }

            CancelReceiveIdleTimeout();

            lock (_receiveBufferLock)
            {
                _receiveBuffer.Clear();
            }

            monitorStopTask = CancelPortMonitor();
        }
        finally
        {
            _lifecycleLock.Release();
        }

        if (monitorStopTask is not null)
            await monitorStopTask;

        RaiseStateChanged();

        if (operationError is not null)
        {
            RaiseError(operationError);
            ExceptionDispatchInfo.Capture(operationError).Throw();
        }
    }

    public async Task SendAsync(ReadOnlyMemory<byte> data, CancellationToken cancellationToken = default)
    {
        Exception? operationError = null;
        await _lifecycleLock.WaitAsync(cancellationToken);

        try
        {
            ObjectDisposedException.ThrowIf(_disposed, this);
            cancellationToken.ThrowIfCancellationRequested();

            if (data.IsEmpty)
                throw new ArgumentException("Data cannot be empty.", nameof(data));

            if (!_serialPort.IsOpen)
                throw new InvalidOperationException($"COM port {PortName} is not open.");

            try
            {
                byte[] buffer = data.ToArray();
                _serialPort.Write(buffer, 0, buffer.Length);
            }
            catch (Exception ex)
            {
                operationError = ex;
            }
        }
        finally
        {
            _lifecycleLock.Release();
        }

        if (operationError is not null)
        {
            RaiseError(operationError);
            ExceptionDispatchInfo.Capture(operationError).Throw();
        }
    }

    public async Task SendTextAsync(string text, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(text);
        cancellationToken.ThrowIfCancellationRequested();

        if (_settings.CommunicationMode != CommunicationMode.Text)
            throw new InvalidOperationException("SendTextAsync is only available in Text communication mode.");

        string terminator = _settings.Terminator switch
        {
            ComTerminator.None => string.Empty,
            ComTerminator.CR => "\r",
            ComTerminator.LF => "\n",
            ComTerminator.CRLF => "\r\n",
            _ => throw new InvalidOperationException("Unsupported COM terminator.")
        };

        Encoding encoding = Encoding.GetEncoding(_settings.EncodingName);
        byte[] data = encoding.GetBytes(text + terminator);
        await SendAsync(data, cancellationToken);
    }

    public async ValueTask DisposeAsync()
    {
        Exception? operationError = null;
        Task? monitorStopTask = null;

        await _lifecycleLock.WaitAsync();

        try
        {
            if (_disposed)
                return;

            _disposed = true;
            _serialPort.DataReceived -= SerialPort_DataReceived;

            try
            {
                if (_serialPort.IsOpen)
                {
                    SetState(ComConnectionState.Closing);
                    _serialPort.Close();
                }

                SetState(ComConnectionState.Closed);
            }
            catch (Exception ex)
            {
                SetState(ComConnectionState.Faulted);
                operationError = ex;
            }

            try
            {
                _serialPort.Dispose();
            }
            catch (Exception ex)
            {
                operationError ??= ex;
            }

            CancelReceiveIdleTimeout();

            lock (_receiveBufferLock)
            {
                _receiveBuffer.Clear();
            }

            monitorStopTask = CancelPortMonitor();
        }
        finally
        {
            _lifecycleLock.Release();
        }

        if (monitorStopTask is not null)
            await monitorStopTask;

        // Wait for any active receive callback to finish.
        lock (_receiveProcessingLock)
        {
        }

        RaiseStateChanged();

        if (operationError is not null)
        {
            RaiseError(operationError);
            ExceptionDispatchInfo.Capture(operationError).Throw();
        }

        DataReceived = null;
        MessageReceived = null;
        StateChanged = null;
        ErrorOccurred = null;

        GC.SuppressFinalize(this);
    }


    //  ----------------------------------------------------------------------------------------
}

