using JsonCore.Services;

namespace ComCore.Configuration;

internal class ComConfigurationLoader
{
    private readonly JsonFileService _jsonService;

    public ComConfigurationLoader()
    {
        _jsonService = new JsonFileService();
    }

    public ComConfiguration? Load(string path)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(path);
        return _jsonService.Load<ComConfiguration>(path);
    }

    public Task<ComConfiguration?> LoadAsync(string path, CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(path);
        return _jsonService.LoadAsync<ComConfiguration>(path, cancellationToken);
    }

    public void Save(string path, ComConfiguration configuration)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(path);
        ArgumentNullException.ThrowIfNull(configuration);

        _jsonService.Save(path, configuration);
    }

    public Task SaveAsync(string path, ComConfiguration configuration, CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(path);
        ArgumentNullException.ThrowIfNull(configuration);

        return _jsonService.SaveAsync(path, configuration, cancellationToken);
    }

    public async Task<ComConfiguration> LoadOrCreateAsync(string path, CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(path);

        if (!File.Exists(path))
        {
            ComConfiguration configuration = new();
            await SaveAsync(path, configuration, cancellationToken);

            return configuration;
        }

        return await LoadAsync(path, cancellationToken)
            ?? throw new InvalidOperationException($"Configuration file '{path}' contains a null configuration.");
    }

}

