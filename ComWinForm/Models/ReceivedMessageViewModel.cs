namespace ComWinForm.Models;

public sealed class ReceivedMessageViewModel
{
    public DateTime Timestamp { get; }
    public byte[] Data { get; }

    public ReceivedMessageViewModel(byte[] data, DateTime timestamp)
    {
        ArgumentNullException.ThrowIfNull(data);

        Data = [.. data];
        Timestamp = timestamp;
    }
}