namespace ComCore.Models;

public class ComDataReceivedEventArgs : EventArgs
{
    public byte[] Data { get; }
    public DateTime Timestamp { get; }
    public ComDataReceivedEventArgs(byte[] data)
    {
        ArgumentNullException.ThrowIfNull(data);
        Data = data;
        Timestamp = DateTime.Now;
    }
}

