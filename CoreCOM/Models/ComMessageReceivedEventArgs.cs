
namespace CoreCOM.Models;

public class ComMessageReceivedEventArgs : EventArgs
{
    public byte[] Data { get; }
    public DateTime Timestamp { get; }
    public ComMessageReceivedEventArgs(byte[] data)
    {
        ArgumentNullException.ThrowIfNull(data);

        Data = data;
        Timestamp = DateTime.Now;
    }
}
