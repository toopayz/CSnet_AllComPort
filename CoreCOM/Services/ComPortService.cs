using System.IO.Ports;
using System.Runtime.ExceptionServices;
using System.Text;
using CoreCOM.Configuration;
using CoreCOM.Enums;
using CoreCOM.Interfaces;
using CoreCOM.Models;

namespace CoreCOM.Services;

public sealed class ComPortService : IComPortService
{
    //  ----------------------------------------------------------------------------------------
    private readonly ComPortSettings _settings;
    private readonly SerialPort _serialPort;
    private readonly SemaphoreSlim _lifecycleLock = new(1, 1);
    private readonly object _stateLock = new();
    private readonly object _stateNotificationLock = new();
    private readonly Queue<ComConnectionStateChangedEventArgs> _pendingStateChanges = [];
    private bool _isDispatchingStateChanges;
    private ComConnectionState _state = ComConnectionState.Closed;
    private bool _disposed;


    //  ----------------------------------------------------------------------------------------
    public string ConnectionId { get; }
    public string PortName => _settings.PortName;
    public ComConnectionState State { get { lock (_stateLock) return _state; } }
    public event EventHandler<ComDataReceivedEventArgs>? DataReceived;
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
            byte[]? receivedData = null;

            _lifecycleLock.Wait();

            try
            {
                if (_disposed || !_serialPort.IsOpen)
                    return;

                int bytesToRead = _serialPort.BytesToRead;

                if (bytesToRead <= 0)
                    return;

                byte[] buffer = new byte[bytesToRead];

                int bytesRead = _serialPort.Read(
                    buffer,
                    0,
                    buffer.Length);

                if (bytesRead <= 0)
                    return;

                if (bytesRead != buffer.Length)
                    Array.Resize(ref buffer, bytesRead);

                receivedData = buffer;
            }
            finally
            {
                _lifecycleLock.Release();
            }

            if (receivedData is not null)
            {
                DataReceived?.Invoke(
                    this,
                    new ComDataReceivedEventArgs(receivedData));
            }
        }
        catch (Exception ex)
        {
            RaiseError(ex);
        }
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
            Terminator = settings.Terminator,
            CommunicationMode = settings.CommunicationMode,
            EncodingName = settings.EncodingName
        };

        List<string> errors = ComConfigurationValidator.ValidateSettings(_settings);
        if (errors.Count > 0)
        {
            throw new ArgumentException(
                "Invalid COM port settings: " + string.Join(" ", errors),
                nameof(settings));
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

            if (_serialPort.IsOpen)
                return;

            SetState(ComConnectionState.Opening);

            try
            {
                _serialPort.Open();

                SetState(ComConnectionState.Open);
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

        await _lifecycleLock.WaitAsync(cancellationToken);

        try
        {
            ObjectDisposedException.ThrowIf(_disposed, this);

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

        GC.SuppressFinalize(this);
    }
    
    private void RaiseError(Exception exception)
    {
        try
        {
            ErrorOccurred?.Invoke(
                this,
                new ComErrorEventArgs(exception));
        }
        catch
        {
            // Prevent exceptions from error subscribers
            // from escaping the COM service.
        }
    }

}
