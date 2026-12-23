namespace ComCore.Models;

public class ComErrorEventArgs : EventArgs
{
    public Exception Exception { get; }
    public DateTime Timestamp { get; }

    public ComErrorEventArgs(Exception exception)
    {
        ArgumentNullException.ThrowIfNull(exception);
        Exception = exception;
        Timestamp = DateTime.Now;
    }
}

