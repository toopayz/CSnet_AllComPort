using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using CoreCOM.Enums;
using CoreCOM.Models;

namespace CoreCOM.WinForm.Models;

public sealed class ConnectionViewModel : INotifyPropertyChanged
{
    private ComConnectionState _state = ComConnectionState.Closed;
    public string ConnectionId { get; }
    public ComPortSettings Settings { get; }
    public ObservableCollection<string> Commands { get; } = [];
    public event PropertyChangedEventHandler? PropertyChanged;
    public ComConnectionState State
    {
        get => _state;
        set
        {
            if (_state == value)
                return;

            _state = value;
            OnPropertyChanged();
        }
    }


    //  ------------------------------------------------------------------------------------------------
    private void OnPropertyChanged([CallerMemberName] string? propertyName = null)
    {
        PropertyChanged?.Invoke(
            this,
            new PropertyChangedEventArgs(propertyName));
    }
    
    private static ComPortSettings CloneSettings(ComPortSettings settings)
    {
        return new ComPortSettings
        {
            PortName = settings.PortName,
            BaudRate = settings.BaudRate,
            DataBits = settings.DataBits,
            Parity = settings.Parity,
            StopBits = settings.StopBits,
            Handshake = settings.Handshake,
            ReadTimeout = settings.ReadTimeout,
            WriteTimeout = settings.WriteTimeout,
            MaxReceiveMessageSize = settings.MaxReceiveMessageSize,
            Terminator = settings.Terminator,
            ReceiveTerminator = settings.ReceiveTerminator,
            CommunicationMode = settings.CommunicationMode,
            EncodingName = settings.EncodingName
        };
    }

    //  ------------------------------------------------------------------------------------------------
    public ConnectionViewModel(string connectionId, ComPortSettings settings, IEnumerable<string>? commands = null, ComConnectionState state = ComConnectionState.Closed)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(connectionId);
        ArgumentNullException.ThrowIfNull(settings);

        ConnectionId = connectionId;
        Settings = CloneSettings(settings);
        _state = state;

        if (commands is not null)
        {
            foreach (string command in commands)
                Commands.Add(command);
        }
    }


    //  ------------------------------------------------------------------------------------------------
}
