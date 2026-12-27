using ComCore.Configuration;
using ComCore.Exceptions;
using ComCore.Interfaces;
using ComCore.Models;

namespace ComCore.Services;

public sealed class ComConfigurationManager : IComConfigurationManager
{

    //  ----------------------------------------------------------------------------------------
    private readonly IComConnectionManager _connectionManager;
    private readonly ComConfigurationLoader _configurationLoader;
    private readonly SemaphoreSlim _operationLock = new(1, 1);
    private string? _configurationPath;
    private ComConfiguration _configuration = new();
    private readonly Dictionary<string, ComPortSettings> _settingsSnapshots = new(StringComparer.OrdinalIgnoreCase);
    private ComConnectionConfiguration[] _publishedConnections = [];
    private void PublishConnectionsSnapshot()
    {
        ComConnectionConfiguration[] snapshot =
            [.. _configuration.Connections.Select(CreateConfigurationSnapshot)];

        Volatile.Write(ref _publishedConnections, snapshot);
    }

    //  ----------------------------------------------------------------------------------------
    public bool ShowTimeLog => _configuration.ShowTimeLog;
    public IReadOnlyList<ComConnectionConfiguration> Connections =>
        [.. Volatile.Read(ref _publishedConnections).Select(CreateConfigurationSnapshot)];


    //  ----------------------------------------------------------------------------------------
    private static ComPortSettings CreateSettingsSnapshot(ComPortSettings settings)
    {
        return new ComPortSettings
        {
            PortName = settings.PortName,
            BaudRate = settings.BaudRate,
            DataBits = settings.DataBits,
            Parity = settings.Parity,
            StopBits = settings.StopBits,
            Handshake = settings.Handshake,
            ReadTimeout = settings.ReadTimeout,
            WriteTimeout = settings.WriteTimeout,
            MaxReceiveMessageSize = settings.MaxReceiveMessageSize,
            Terminator = settings.Terminator,
            ReceiveTerminator = settings.ReceiveTerminator,
            CommunicationMode = settings.CommunicationMode,
            EncodingName = settings.EncodingName
        };
    }

    private static bool SettingsChanged(ComPortSettings current, ComPortSettings snapshot)
    {
        return
            !string.Equals(current.PortName, snapshot.PortName, StringComparison.OrdinalIgnoreCase) ||
            current.BaudRate != snapshot.BaudRate ||
            current.DataBits != snapshot.DataBits ||
            current.Parity != snapshot.Parity ||
            current.StopBits != snapshot.StopBits ||
            current.Handshake != snapshot.Handshake ||
            current.ReadTimeout != snapshot.ReadTimeout ||
            current.WriteTimeout != snapshot.WriteTimeout ||
            current.MaxReceiveMessageSize != snapshot.MaxReceiveMessageSize ||
            current.Terminator != snapshot.Terminator ||
            current.ReceiveTerminator != snapshot.ReceiveTerminator ||
            current.CommunicationMode != snapshot.CommunicationMode ||
            !string.Equals(current.EncodingName, snapshot.EncodingName, StringComparison.OrdinalIgnoreCase);
    }

    private ComConfiguration CreateUpdatedConfiguration(ComConnectionConfiguration existing, ComConnectionConfiguration updated)
    {
        return new ComConfiguration
        {
            ShowTimeLog = _configuration.ShowTimeLog,
            Connections = [.. _configuration.Connections
            .Select(x => ReferenceEquals(x, existing) ? updated : x)]
        };
    }
    
    private static ComConnectionConfiguration CreateConfigurationSnapshot(ComConnectionConfiguration configuration)
    {
        return new ComConnectionConfiguration
        {
            ConnectionId = configuration.ConnectionId,
            ComPort = CreateSettingsSnapshot(configuration.ComPort),
            Commands = configuration.Commands is null
                ? null!
                : [.. configuration.Commands]
        };
    }


    //  ----------------------------------------------------------------------------------------
    public ComConfigurationManager(IComConnectionManager connectionManager)
    {
        ArgumentNullException.ThrowIfNull(connectionManager);

        _connectionManager = connectionManager;
        _configurationLoader = new ComConfigurationLoader();
    }
    
    public IComPortService? GetConnection(string connectionId)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(connectionId);
        return _connectionManager.GetConnection(connectionId);
    }

    public async Task LoadAsync(string path, CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(path);

        await _operationLock.WaitAsync(cancellationToken);
        try
        {
            if (_configurationPath is not null)
                throw new InvalidOperationException("Configuration has already been loaded.");

            ComConfiguration configuration =
                await _configurationLoader.LoadOrCreateAsync(path, cancellationToken);

            // Validate the complete configuration before creating live connections.
            List<string> validationErrors = ComConfigurationValidator.Validate(configuration);

            if (validationErrors.Count > 0)
            {
                throw new InvalidOperationException(
                    "Invalid COM configuration:" +
                    Environment.NewLine +
                    string.Join(Environment.NewLine, validationErrors));
            }

            List<string> createdConnectionIds = [];

            try
            {
                // Create live connections.
                foreach (ComConnectionConfiguration item in configuration.Connections)
                {
                    cancellationToken.ThrowIfCancellationRequested();

                    _connectionManager.CreateConnection(item.ConnectionId, item.ComPort);
                    createdConnectionIds.Add(item.ConnectionId);
                }

                // Commit configuration only after all connections are created.
                _settingsSnapshots.Clear();

                foreach (ComConnectionConfiguration item in configuration.Connections)
                {
                    _settingsSnapshots[item.ConnectionId] = CreateSettingsSnapshot(item.ComPort);
                }

                _configuration = configuration;
                _configurationPath = path;
                PublishConnectionsSnapshot();
            }
            catch (Exception loadException)
            {
                List<Exception> rollbackErrors = [];

                // Remove every connection created during this load attempt.
                foreach (string connectionId in createdConnectionIds)
                {
                    try
                    {
                        await _connectionManager.RemoveConnectionAsync(connectionId, CancellationToken.None);
                    }
                    catch (Exception rollbackException)
                    {
                        rollbackErrors.Add(rollbackException);
                    }
                }

                if (rollbackErrors.Count > 0)
                {
                    throw new AggregateException(
                        "Loading COM configuration failed, and one or more created connections could not be removed.",
                        [loadException, .. rollbackErrors]);
                }

                throw;
            }
        }
        finally
        {
            _operationLock.Release();
        }
    }

    public async Task UpdateShowTimeLogAsync(bool showTimeLog, CancellationToken cancellationToken = default)
    {
        await _operationLock.WaitAsync(cancellationToken);

        try
        {
            if (_configurationPath is null)
                throw new InvalidOperationException("Configuration has not been loaded.");

            if (_configuration.ShowTimeLog == showTimeLog)
                return;

            ComConfiguration updatedConfiguration = new()
            {
                ShowTimeLog = showTimeLog,
                Connections = [.. _configuration.Connections]
            };

            // Save candidate configuration first.
            await _configurationLoader.SaveAsync(
                _configurationPath,
                updatedConfiguration,
                cancellationToken);

            // Commit only after saving succeeds.
            _configuration = updatedConfiguration;
        }
        finally
        {
            _operationLock.Release();
        }
    }

    public async Task SaveAsync(CancellationToken cancellationToken = default)
    {
        await _operationLock.WaitAsync(cancellationToken);

        try
        {
            await SaveConfigurationAsync(cancellationToken);
        }
        finally
        {
            _operationLock.Release();
        }
    }

    private async Task SaveConfigurationAsync(CancellationToken cancellationToken = default)
    {
        if (_configurationPath is null)
            throw new InvalidOperationException("Configuration has not been loaded.");

        await _configurationLoader.SaveAsync(
            _configurationPath,
            _configuration,
            cancellationToken);
    }

    public async Task AddConnectionAsync(ComConnectionConfiguration configuration, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(configuration);
        ArgumentException.ThrowIfNullOrWhiteSpace(configuration.ConnectionId);
        ArgumentNullException.ThrowIfNull(configuration.ComPort);

        await _operationLock.WaitAsync(cancellationToken);
        try
        {
            if (_configurationPath is null)
                throw new InvalidOperationException("Configuration has not been loaded.");

            ComConnectionConfiguration configurationSnapshot = CreateConfigurationSnapshot(configuration);

            // Validate the candidate configuration before creating a live connection.
            ComConfiguration candidateConfiguration = new()
            {
                ShowTimeLog = _configuration.ShowTimeLog,
                Connections = [.. _configuration.Connections, configurationSnapshot]
            };

            List<string> validationErrors = ComConfigurationValidator.Validate(candidateConfiguration);

            if (validationErrors.Count > 0)
            {
                throw new InvalidOperationException(
                    "Invalid COM configuration:" +
                    Environment.NewLine +
                    string.Join(Environment.NewLine, validationErrors));
            }

            cancellationToken.ThrowIfCancellationRequested();

            // Create the runtime connection.
            _connectionManager.CreateConnection(configurationSnapshot.ConnectionId, configurationSnapshot.ComPort);

            // Add the persistent configuration and settings snapshot.
            _configuration.Connections.Add(configurationSnapshot);
            _settingsSnapshots[configurationSnapshot.ConnectionId] = CreateSettingsSnapshot(configurationSnapshot.ComPort);

            try
            {
                await SaveConfigurationAsync(cancellationToken);
            }
            catch (Exception saveException)
            {
                // Roll back in-memory configuration and settings snapshot.
                _configuration.Connections.Remove(configurationSnapshot);
                _settingsSnapshots.Remove(configurationSnapshot.ConnectionId);

                try
                {
                    // Remove the runtime connection created earlier.
                    await _connectionManager.RemoveConnectionAsync(
                        configurationSnapshot.ConnectionId,
                        CancellationToken.None);
                }
                catch (Exception rollbackException)
                {
                    throw new AggregateException(
                        "Saving the configuration failed, and removing the newly created connection also failed.",
                        saveException,
                        rollbackException);
                }

                throw;
            }

            PublishConnectionsSnapshot();
        }
        finally
        {
            _operationLock.Release();
        }
    }

    public async Task RemoveConnectionAsync(string connectionId, CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(connectionId);
        await _operationLock.WaitAsync(cancellationToken);
        try
        {
            if (_configurationPath is null)
                throw new InvalidOperationException("Configuration has not been loaded.");

            ComConnectionConfiguration? existing =
                _configuration.Connections.FirstOrDefault(
                    x => string.Equals(
                        x.ConnectionId,
                        connectionId,
                        StringComparison.OrdinalIgnoreCase));

            if (existing is null)
                return;

            cancellationToken.ThrowIfCancellationRequested();

            // Prepare configuration without the connection.
            ComConfiguration updatedConfiguration = new()
            {
                ShowTimeLog = _configuration.ShowTimeLog,
                Connections = [.. _configuration.Connections
                    .Where(x => !string.Equals(
                        x.ConnectionId,
                        connectionId,
                        StringComparison.OrdinalIgnoreCase))]
            };

            // Persist candidate configuration first.
            await _configurationLoader.SaveAsync(
                _configurationPath,
                updatedConfiguration,
                cancellationToken);

            // Remove runtime connection.
            try
            {
                await _connectionManager.RemoveConnectionAsync(connectionId, cancellationToken);
            }
            catch (Exception removalException)
            {
                // Restore previous configuration on disk.
                try
                {
                    await _configurationLoader.SaveAsync(
                        _configurationPath,
                        _configuration,
                        CancellationToken.None);
                }
                catch (Exception rollbackException)
                {
                    throw new AggregateException(
                        "Connection removal failed, and restoring the previous configuration also failed.",
                        removalException,
                        rollbackException);
                }

                throw;
            }
            // Commit in-memory configuration.
            _configuration = updatedConfiguration;
            _settingsSnapshots.Remove(connectionId);
            PublishConnectionsSnapshot();
        }
        finally
        {
            _operationLock.Release();
        }
    }

    public async Task UpdateConnectionAsync(ComConnectionConfiguration configuration, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(configuration);
        ArgumentException.ThrowIfNullOrWhiteSpace(configuration.ConnectionId);
        ArgumentNullException.ThrowIfNull(configuration.ComPort);

        await _operationLock.WaitAsync(cancellationToken);
        try
        {
            if (_configurationPath is null)
                throw new InvalidOperationException("Configuration has not been loaded.");

            cancellationToken.ThrowIfCancellationRequested();

            ComConnectionConfiguration configurationSnapshot = CreateConfigurationSnapshot(configuration);

            ComConnectionConfiguration? existing =
                _configuration.Connections.FirstOrDefault(
                    x => string.Equals(
                        x.ConnectionId,
                        configuration.ConnectionId,
                        StringComparison.OrdinalIgnoreCase))
                ?? throw new InvalidOperationException($"Connection ID '{configuration.ConnectionId}' does not exist.");

            if (!_settingsSnapshots.TryGetValue(configuration.ConnectionId, out ComPortSettings? snapshot))
                throw new InvalidOperationException($"Settings snapshot for '{configuration.ConnectionId}' was not found.");

            // Prepare the updated configuration without modifying the current one.
            ComConfiguration updatedConfiguration = CreateUpdatedConfiguration(existing, configurationSnapshot);

            // Validate the updated configuration before saving or replacing the connection.
            List<string> validationErrors = ComConfigurationValidator.Validate(updatedConfiguration);

            if (validationErrors.Count > 0)
            {
                throw new InvalidOperationException("Invalid COM configuration:" + Environment.NewLine
                    + string.Join(Environment.NewLine, validationErrors));
            }

            // Save the candidate configuration first.
            await _configurationLoader.SaveAsync(_configurationPath, updatedConfiguration, cancellationToken);

            // Commit the in-memory configuration and settings snapshot.
            bool settingsChanged = SettingsChanged(configurationSnapshot.ComPort, snapshot);
            bool replacementCleanupFailed = false;

            if (settingsChanged)
            {
                try
                {
                    await _connectionManager.ReplaceConnectionAsync(
                        configurationSnapshot.ConnectionId,
                        configurationSnapshot.ComPort,
                        cancellationToken);
                }
                catch (ComConnectionReplacementException)
                {
                    // Replacement succeeded, but disposing the old connection failed.
                    replacementCleanupFailed = true;
                }
                catch (Exception replacementException)
                {
                    // Replacement was not installed. Restore the previous JSON.
                    try
                    {
                        await _configurationLoader.SaveAsync(
                            _configurationPath,
                            _configuration,
                            CancellationToken.None);
                    }
                    catch (Exception rollbackException)
                    {
                        throw new AggregateException(
                            "Connection replacement failed, and restoring the previous configuration also failed.",
                            replacementException,
                            rollbackException);
                    }

                    throw;
                }
            }

            // Commit only after the replacement has succeeded or was installed.
            _configuration = updatedConfiguration;
            _settingsSnapshots[configurationSnapshot.ConnectionId] = CreateSettingsSnapshot(configurationSnapshot.ComPort);
            PublishConnectionsSnapshot();

            if (replacementCleanupFailed)
            {
                throw new InvalidOperationException(
                    $"Connection '{configuration.ConnectionId}' was updated, " +
                    "but the previous connection could not be disposed.");
            }
        }
        finally
        {
            _operationLock.Release();
        }
    }


    //  ----------------------------------------------------------------------------------------
}

