namespace ComWinForm.Models;

public sealed class ComConnectionMessageReceivedEventArgs : EventArgs
{
    public string ConnectionId { get; }
    public byte[] Data { get; }
    public DateTime Timestamp { get; }

    public ComConnectionMessageReceivedEventArgs(string connectionId, byte[] data, DateTime timestamp)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(connectionId);
        ArgumentNullException.ThrowIfNull(data);

        ConnectionId = connectionId;
        Data = data;
        Timestamp = timestamp;
    }
}