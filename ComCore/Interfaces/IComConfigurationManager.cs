using ComCore.Configuration;

namespace ComCore.Interfaces;

public interface IComConfigurationManager
{
    IReadOnlyList<ComConnectionConfiguration> Connections { get; }
    Task LoadAsync(string path, CancellationToken cancellationToken = default);
    Task SaveAsync(CancellationToken cancellationToken = default);
    Task AddConnectionAsync(ComConnectionConfiguration configuration, CancellationToken cancellationToken = default);
    Task RemoveConnectionAsync(string connectionId, CancellationToken cancellationToken = default);
    Task UpdateConnectionAsync(ComConnectionConfiguration configuration, CancellationToken cancellationToken = default);
    IComPortService? GetConnection(string connectionId);
}
