using ComCore.Enums;

namespace ComCore.Models;

public class ComConnectionStateChangedEventArgs(ComConnectionState previousState, ComConnectionState currentState) : EventArgs
{
    public ComConnectionState PreviousState { get; } = previousState;
    public ComConnectionState CurrentState { get; } = currentState;
    public DateTime Timestamp { get; } = DateTime.Now;
}
