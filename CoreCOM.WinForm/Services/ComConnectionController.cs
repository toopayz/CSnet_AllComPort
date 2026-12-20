
using System.Collections.ObjectModel;
using CoreCOM.Configuration;
using CoreCOM.Interfaces;
using CoreCOM.Models;
using CoreCOM.WinForm.Models;

namespace CoreCOM.WinForm.Services;

public sealed class ComConnectionController : IDisposable
{
    //  ------------------------------------------------------------------------------------------------
    private readonly IComConfigurationManager _configurationManager;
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

        return _configurationManager.GetConnection(connectionId)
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
    public ComConnectionController(IComConfigurationManager configurationManager)
    {
        ArgumentNullException.ThrowIfNull(configurationManager);
        _configurationManager = configurationManager;
        _synchronizationContext = SynchronizationContext.Current
            ?? throw new InvalidOperationException("ComConnectionController must be created on the UI thread.");
    }

    public async Task<ConnectionViewModel> CreateConnectionAsync(string connectionId, ComPortSettings settings,
        IEnumerable<string>? commands = null, CancellationToken cancellationToken = default)
    {
        ThrowIfDisposed();

        ArgumentException.ThrowIfNullOrWhiteSpace(connectionId);
        ArgumentNullException.ThrowIfNull(settings);

        ComConnectionConfiguration configuration = new()
        {
            ConnectionId = connectionId,
            ComPort = settings,
            Commands = commands?.ToList() ?? []
        };

        await _configurationManager.AddConnectionAsync(configuration, cancellationToken);

        IComPortService connection =
            _configurationManager.GetConnection(connectionId)
            ?? throw new InvalidOperationException($"Connection '{connectionId}' was not found after creation.");

        return RegisterConnection(
            connection,
            settings,
            configuration.Commands);
    }

    public ConnectionViewModel RegisterConnection(IComPortService connection, ComPortSettings settings, IEnumerable<string>? commands = null)
    {
        ThrowIfDisposed();

        ArgumentNullException.ThrowIfNull(connection);
        ArgumentNullException.ThrowIfNull(settings);

        if (_eventHandlers.ContainsKey(connection.ConnectionId))
        {
            throw new InvalidOperationException($"Connection '{connection.ConnectionId}' is already registered.");
        }

        ConnectionViewModel viewModel = new(
            connection.ConnectionId,
            settings,
            commands);

        // Subscribe to connection events.
        void StateChangedHandler(object? _, ComConnectionStateChangedEventArgs e)
        {
            PostToUi(() => viewModel.State = e.CurrentState);
        }

        void DataReceivedHandler(object? sender, ComDataReceivedEventArgs e)
        {
            PostToUi(() => DataReceived?.Invoke(this, e));
        }

        void MessageReceivedHandler(object? sender, ComMessageReceivedEventArgs e)
        {
            PostToUi(() => MessageReceived?.Invoke(this, e));
        }

        void ErrorOccurredHandler(object? sender, ComErrorEventArgs e)
        {
            PostToUi(() => ErrorOccurred?.Invoke(this, e));
        }

        connection.DataReceived += DataReceivedHandler;
        connection.MessageReceived += MessageReceivedHandler;
        connection.ErrorOccurred += ErrorOccurredHandler;
        connection.StateChanged += StateChangedHandler;

        _eventHandlers.Add(
            connection.ConnectionId,
            new ConnectionEventHandlers(
                connection,
                StateChangedHandler,
                DataReceivedHandler,
                MessageReceivedHandler,
                ErrorOccurredHandler));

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

        IComPortService? connection = _configurationManager.GetConnection(connectionId);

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
            await _configurationManager.RemoveConnectionAsync(connectionId, cancellationToken);
        }
        catch
        {
            // Check whether the connection still exists in the manager.
            if (_configurationManager.GetConnection(connectionId) is not null)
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
