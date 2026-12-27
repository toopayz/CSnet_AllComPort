using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using ComCore.Enums;
using ComCore.Models;
using ComWinForm.Services;

namespace ComWinForm.Models;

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
    public List<byte[]> ReceivedData { get; } = [];
    public List<ReceivedMessageViewModel> ReceivedMessages { get; } = [];

    //  ---------------------------------------------------------
    private bool _startLog = true;
    private ComLogFileService? _logFileService;
    public string LogFilePath => _logFileService?.CurrentLogFilePath ?? string.Empty;
    public bool StartLog { get => _startLog;
        set
        {
            if (_startLog == value)
                return;

            _startLog = value;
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

    public void RestoreSettings(ComPortSettings settings)
    {
        ArgumentNullException.ThrowIfNull(settings);

        Settings.PortName = settings.PortName;
        Settings.BaudRate = settings.BaudRate;
        Settings.DataBits = settings.DataBits;
        Settings.Parity = settings.Parity;
        Settings.StopBits = settings.StopBits;
        Settings.Handshake = settings.Handshake;
        Settings.ReadTimeout = settings.ReadTimeout;
        Settings.WriteTimeout = settings.WriteTimeout;
        Settings.MaxReceiveMessageSize = settings.MaxReceiveMessageSize;
        Settings.Terminator = settings.Terminator;
        Settings.ReceiveTerminator = settings.ReceiveTerminator;
        Settings.CommunicationMode = settings.CommunicationMode;
        Settings.EncodingName = settings.EncodingName;
    }

    public void AddReceivedData(byte[] data)
    {
        ArgumentNullException.ThrowIfNull(data);

        ReceivedData.Add([.. data]);
    }

    public void AddReceivedMessage(byte[] data, DateTime timestamp)
    {
        ArgumentNullException.ThrowIfNull(data);

        ReceivedMessages.Add(new ReceivedMessageViewModel(data, timestamp));
    }

    public void ClearReceivedData()
    {
        ReceivedData.Clear();
        ReceivedMessages.Clear();
    }


    //  ------------------------------------------------------------------------------------------------
    public void InitializeLog(string applicationRoot)
    {
        _logFileService ??= new ComLogFileService(applicationRoot, ConnectionId);
        OnPropertyChanged(nameof(LogFilePath));
    }

    public void CreateNewLog()
    {
        if (_logFileService is null)
            return;

        _logFileService.CreateNewLog();
        OnPropertyChanged(nameof(LogFilePath));
    }

    public void AppendLog(byte[] data, DateTime timestamp, string receiveMode)
    {
        ArgumentNullException.ThrowIfNull(data);

        if (!StartLog || _logFileService is null)
            return;

        _logFileService.Append(
            data,
            timestamp,
            receiveMode,
            Settings.EncodingName);
    }


    //  ------------------------------------------------------------------------------------------------
}


