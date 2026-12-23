using ComCore.Enums;
using ComCore.Models;

namespace ComCore.Interfaces;

public interface IComPortService : IAsyncDisposable
{
    string PortName { get; }
    string ConnectionId { get; }
    ComConnectionState State { get; }
    event EventHandler<ComDataReceivedEventArgs>? DataReceived;
    event EventHandler<ComMessageReceivedEventArgs>? MessageReceived;
    event EventHandler<ComConnectionStateChangedEventArgs>? StateChanged;
    event EventHandler<ComErrorEventArgs>? ErrorOccurred;
    Task OpenAsync(CancellationToken cancellationToken = default);
    Task CloseAsync(CancellationToken cancellationToken = default);
    Task SendAsync(ReadOnlyMemory<byte> data, CancellationToken cancellationToken = default);
    Task SendTextAsync(string text, CancellationToken cancellationToken = default);
}

