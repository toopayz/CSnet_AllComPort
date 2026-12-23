using ComCore.Models;

namespace ComCore.Interfaces;

public interface IComConnectionManager : IAsyncDisposable
{
    IReadOnlyCollection<IComPortService> Connections { get; }
    IComPortService CreateConnection(string connectionId, ComPortSettings settings);
    IComPortService? GetConnection(string connectionId);
    Task RemoveConnectionAsync(string connectionId, CancellationToken cancellationToken = default);
    Task ReplaceConnectionAsync(string connectionId, ComPortSettings settings, CancellationToken cancellationToken = default);
}
