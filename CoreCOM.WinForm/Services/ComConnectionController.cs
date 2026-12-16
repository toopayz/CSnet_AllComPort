
using System.Collections.ObjectModel;
using CoreCOM.Interfaces;
using CoreCOM.Models;
using CoreCOM.WinForm.Models;

namespace CoreCOM.WinForm.Services;

public sealed class ComConnectionController : IDisposable
{
    //  ------------------------------------------------------------------------------------------------
    private readonly IComConnectionManager _connectionManager;
    private readonly SynchronizationContext _synchronizationContext;
    private readonly Dictionary<string, ConnectionEventHandlers > _eventHandlers = [];
    private sealed record ConnectionEventHandlers(
        IComPortService Connection,
        EventHandler<ComConnectionStateChangedEventArgs> StateChanged,
        EventHandler<ComDataReceivedEventArgs> DataReceived,
        EventHandler<ComMessageReceivedEventArgs> MessageReceived,
        EventHandler<ComErrorEventArgs> ErrorOccurred);
    private bool _disposed;


    //  ------------------------------------------------------------------------------------------------
    public ObservableCollection<ConnectionViewModel> Connections { get; } = [];
    public event EventHandler<ComDataReceivedEventArgs>? DataReceived;
    public event EventHandler<ComMessageReceivedEventArgs>? MessageReceived;
    public event EventHandler<ComErrorEventArgs>? ErrorOccurred;


    //  ------------------------------------------------------------------------------------------------
    private IComPortService GetConnection(string connectionId)
    {
        ThrowIfDisposed();
        ArgumentException.ThrowIfNullOrWhiteSpace(connectionId);

        return _connectionManager.GetConnection(connectionId)
            ?? throw new InvalidOperationException($"Connection '{connectionId}' does not exist.");
    }
    
    private void ThrowIfDisposed()
    {
        ObjectDisposedException.ThrowIf(
            Volatile.Read(ref _disposed),
            this);
    }

    private void PostToUi(Action action)
    {
        _synchronizationContext.Post(
            _ =>
            {
                if (!Volatile.Read(ref _disposed))
                    action();
            },
            null);
    }


    //  ------------------------------------------------------------------------------------------------
    public ComConnectionController(IComConnectionManager connectionManager)
    {
        ArgumentNullException.ThrowIfNull(connectionManager);
        _connectionManager = connectionManager;
        _synchronizationContext = SynchronizationContext.Current
            ?? throw new InvalidOperationException("ComConnectionController must be created on the UI thread.");
    }

    public ConnectionViewModel CreateConnection(string connectionId, ComPortSettings settings, IEnumerable<string>? commands = null)
    {
        ThrowIfDisposed();
        ArgumentException.ThrowIfNullOrWhiteSpace(connectionId);
        ArgumentNullException.ThrowIfNull(settings);
        ConnectionViewModel viewModel = new(connectionId, settings, commands);

        IComPortService connection = _connectionManager.CreateConnection(connectionId, settings);

        //  Subscribe to the StateChanged event
        void stateChangedHandler(object? _, ComConnectionStateChangedEventArgs e)
        {
            PostToUi(() => viewModel.State = e.CurrentState);
        }

        //  Subscribe to the DataReceived events
        void DataReceivedHandler(object? sender, ComDataReceivedEventArgs e)
        {
            PostToUi(() => DataReceived?.Invoke(this, e));
        }

        //  Subscribe to the MessageReceived events
        void MessageReceivedHandler(object? sender, ComMessageReceivedEventArgs e)
        {
            PostToUi(() => MessageReceived?.Invoke(this, e));
        }
        //  Subscribe to the ErrorOccurred event
        void ErrorOccurredHandler(object? sender, ComErrorEventArgs e)
        {
            PostToUi(() => ErrorOccurred?.Invoke(this, e));
        }

        connection.DataReceived += DataReceivedHandler;
        connection.MessageReceived += MessageReceivedHandler;
        connection.ErrorOccurred += ErrorOccurredHandler;
        connection.StateChanged += stateChangedHandler;

        //  Store the event handlers for later unsubscription
        _eventHandlers.Add(connectionId,
            new ConnectionEventHandlers(
                connection,
                stateChangedHandler,
                DataReceivedHandler,
                MessageReceivedHandler,
                ErrorOccurredHandler));

        //  Add the UI-facing model to the collection
        Connections.Add(viewModel);

        return viewModel;
    }

    public async Task RemoveConnectionAsync(string connectionId, CancellationToken cancellationToken = default)
    {
        ThrowIfDisposed();
        ArgumentException.ThrowIfNullOrWhiteSpace(connectionId);
        ConnectionViewModel? viewModel = Connections
            .FirstOrDefault(x => x.ConnectionId == connectionId);

        if (viewModel is null)
            return;

        IComPortService? connection = _connectionManager.GetConnection(connectionId);

        if (connection is null)
            return;

        if (!_eventHandlers.Remove(connectionId, out ConnectionEventHandlers? handlers))
        {
            throw new InvalidOperationException($"Event handlers for connection '{connectionId}' were not found.");
        }

        // Unsubscribe before disposing the CoreCOM connection.
        connection.StateChanged -= handlers.StateChanged;
        connection.DataReceived -= handlers.DataReceived;
        connection.MessageReceived -= handlers.MessageReceived;
        connection.ErrorOccurred -= handlers.ErrorOccurred;

        try
        {
            await _connectionManager.RemoveConnectionAsync(connectionId, cancellationToken);
        }
        catch
        {
            // Check whether the connection still exists in the manager.
            if (_connectionManager.GetConnection(connectionId) is not null)
            {
                // Removal did not complete; restore subscriptions.
                connection.StateChanged += handlers.StateChanged;
                connection.DataReceived += handlers.DataReceived;
                connection.MessageReceived += handlers.MessageReceived;
                connection.ErrorOccurred += handlers.ErrorOccurred;

                _eventHandlers.Add(connectionId, handlers);
            }
            else
            {
                // Connection was removed, even though disposal failed.
                Connections.Remove(viewModel);
            }

            throw;
        }

        Connections.Remove(viewModel);
    }

    public async Task OpenConnectionAsync(string connectionId, CancellationToken cancellationToken = default)
    {
        IComPortService connection = GetConnection(connectionId);
        await connection.OpenAsync(cancellationToken);
    }

    public async Task CloseConnectionAsync(string connectionId, CancellationToken cancellationToken = default)
    {
        IComPortService connection = GetConnection(connectionId);
        await connection.CloseAsync(cancellationToken);
    }

    public async Task SendTextAsync(string connectionId, string text, CancellationToken cancellationToken = default)
    {
        IComPortService connection = GetConnection(connectionId);
        await connection.SendTextAsync(text, cancellationToken);
    }

    public async Task SendAsync(string connectionId, ReadOnlyMemory<byte> data, CancellationToken cancellationToken = default)
    {
        IComPortService connection = GetConnection(connectionId);
        await connection.SendAsync(data, cancellationToken);
    }

    public void Dispose()
    {
        if (Volatile.Read(ref _disposed))
            return;

        Volatile.Write(ref _disposed, true);

        foreach (ConnectionEventHandlers handlers in _eventHandlers.Values)
        {
            handlers.Connection.StateChanged -= handlers.StateChanged;
            handlers.Connection.DataReceived -= handlers.DataReceived;
            handlers.Connection.MessageReceived -= handlers.MessageReceived;
            handlers.Connection.ErrorOccurred -= handlers.ErrorOccurred;
        }

        _eventHandlers.Clear();
        Connections.Clear();
    }

}
