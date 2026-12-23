namespace ComCore.Exceptions;

public sealed class ComConnectionReplacementException : Exception
{
    public string ConnectionId { get; }
    public bool ReplacementInstalled => true;

    public ComConnectionReplacementException(
        string connectionId,
        Exception innerException)
        : base(
            $"Connection '{connectionId}' was replaced, but the old connection could not be disposed.",
            innerException)
    {
        ConnectionId = connectionId;
    }
}
