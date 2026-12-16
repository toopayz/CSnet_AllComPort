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


    //  ------------------------------------------------------------------------------------------------
    public ConnectionViewModel(string connectionId, ComPortSettings settings, IEnumerable<string>? commands = null)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(connectionId);
        ArgumentNullException.ThrowIfNull(settings);

        ConnectionId = connectionId;
        Settings = settings;

        if (commands is not null)
        {
            foreach (string command in commands)
                Commands.Add(command);
        }
    }
}
