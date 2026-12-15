using JsonCore.Services;

namespace CoreCOM.Configuration;

public class ComConfigurationLoader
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
}
