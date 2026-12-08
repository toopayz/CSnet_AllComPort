using CoreCOM.Enums;

namespace CoreCOM.Models;

public class ComConnectionStateChangedEventArgs : EventArgs
{
    public ComConnectionState PreviousState { get; }
    public ComConnectionState CurrentState { get; }
    public DateTime Timestamp { get; }

    public ComConnectionStateChangedEventArgs(ComConnectionState previousState, ComConnectionState currentState)
    {
        PreviousState = previousState;
        CurrentState = currentState;
        Timestamp = DateTime.Now;
    }
}
