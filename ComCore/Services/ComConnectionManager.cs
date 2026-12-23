using ComCore.Exceptions;
using ComCore.Interfaces;
using ComCore.Models;

namespace ComCore.Services;

public sealed class ComConnectionManager : IComConnectionManager
{
    //  ----------------------------------------------------------------------------------------
    private readonly Dictionary<string, IComPortService> _connections = new(StringComparer.OrdinalIgnoreCase);
    private readonly SemaphoreSlim _lifecycleLock = new(1, 1);
    private readonly object _syncLock = new();
    private bool _disposed;


    //  ----------------------------------------------------------------------------------------
    public IReadOnlyCollection<IComPortService> Connections
    {
        get
        {
            lock (_syncLock)
            {
                return [.. _connections.Values];
            }
        }
    }


    //  ----------------------------------------------------------------------------------------
    public IComPortService CreateConnection(string connectionId, ComPortSettings settings)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(connectionId);
        ArgumentNullException.ThrowIfNull(settings);

        lock (_syncLock)
        {
            ObjectDisposedException.ThrowIf(_disposed, this);
            if (_connections.ContainsKey(connectionId))
                throw new InvalidOperationException($"Connection ID '{connectionId}' already exists.");

            IComPortService connection = new ComPortService(connectionId, settings);
            _connections.Add(connectionId, connection);

            return connection;
        }
    }

    public IComPortService? GetConnection(string connectionId)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(connectionId);

        lock (_syncLock)
        {
            _connections.TryGetValue(connectionId, out IComPortService? connection);

            return connection;
        }
    }

    public async Task RemoveConnectionAsync(string connectionId, CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(connectionId);

        await _lifecycleLock.WaitAsync(cancellationToken);

        try
        {
            IComPortService? connection;

            lock (_syncLock)
            {
                ObjectDisposedException.ThrowIf(_disposed, this);
                if (!_connections.Remove(connectionId, out connection))
                    return;
            }

            await connection.DisposeAsync();
        }
        finally
        {
            _lifecycleLock.Release();
        }
    }

    public async Task ReplaceConnectionAsync(string connectionId, ComPortSettings settings, CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(connectionId);
        ArgumentNullException.ThrowIfNull(settings);

        await _lifecycleLock.WaitAsync(cancellationToken);

        try
        {
            IComPortService oldConnection;
            IComPortService newConnection;

            lock (_syncLock)
            {
                ObjectDisposedException.ThrowIf(_disposed, this);

                if (!_connections.TryGetValue(
                    connectionId,
                    out oldConnection!))
                {
                    throw new InvalidOperationException($"Connection '{connectionId}' does not exist.");
                }

                // Construct first. If this fails, the old connection remains.
                newConnection = new ComPortService(connectionId, settings);

                // Atomically replace the registered connection.
                _connections[connectionId] = newConnection;
            }

            // Dispose the old connection after replacement.
            try
            {
                await oldConnection.DisposeAsync();
            }
            catch (Exception ex)
            {
                throw new ComConnectionReplacementException(connectionId, ex);
            }
        }
        finally
        {
            _lifecycleLock.Release();
        }
    }

    public async ValueTask DisposeAsync()
    {
        await _lifecycleLock.WaitAsync();

        try
        {
            IComPortService[] connections;

            lock (_syncLock)
            {
                if (_disposed)
                    return;

                _disposed = true;

                connections = [.. _connections.Values];
                _connections.Clear();
            }

            List<Exception> errors = [];

            foreach (IComPortService connection in connections)
            {
                try
                {
                    await connection.DisposeAsync();
                }
                catch (Exception ex)
                {
                    errors.Add(ex);
                }
            }

            if (errors.Count > 0)
            {
                throw new AggregateException("One or more COM connections failed to dispose.", errors);
            }
        }
        finally
        {
            _lifecycleLock.Release();
        }
    }

    //  ----------------------------------------------------------------------------------------
}
