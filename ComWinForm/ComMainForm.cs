using System.ComponentModel;
using ComCore.Configuration;
using ComCore.Enums;
using ComCore.Interfaces;
using ComCore.Models;
using ComWinForm.Forms;
using ComWinForm.Models;
using ComWinForm.Services;

namespace ComWinForm;

public partial class ComMainForm : Form
{
    //  ----------------------------------------------------------------------------------------
    private string _receiveMode = "ASCII";
    private readonly string _configurationFile;
    private int _previousSettingsHeight;
    private readonly IComConfigurationManager _configurationManager;
    private ConnectionViewModel? _selectedConnection;
    private ComConnectionController? _connectionController;
    private ComConnectionController ConnectionController => _connectionController
        ?? throw new InvalidOperationException("Connection controller has not been initialized.");


    //  ----------------------------------------------------------------------------------------
    public event EventHandler<ComConnectionDataReceivedEventArgs>? ConnectionDataReceived;
    public event EventHandler<ComConnectionMessageReceivedEventArgs>? ConnectionMessageReceived;


    //  ----------------------------------------------------------------------------------------
    public ComMainForm(IComConfigurationManager configurationManager, string configurationFile)
    {
        ArgumentNullException.ThrowIfNull(configurationManager);
        ArgumentException.ThrowIfNullOrWhiteSpace(configurationFile);

        _configurationManager = configurationManager;
        _configurationFile = Path.GetFullPath(configurationFile);

        InitializeComponent();

        _receiveMode = dataReceivingView.ReceiveMode;
        _previousSettingsHeight = comPortSettingsView.Height;
        dataReceivingView.ClearRequested += DataReceivingView_ClearRequested;
        dataSendingView.SendRequested += DataSendingView_SendRequested;
        dataReceivingView.ReceiveModeChanged += DataReceivingView_ReceiveModeChanged;
        dataReceivingView.ShowTimeStampChanged += DataReceivingView_ShowTimeStampChanged;
        dataReceivingView.CopyLogFileRequested += DataReceivingView_CopyLogFileRequested;
        dataReceivingView.NewLogRequested += DataReceivingView_NewLogRequested;
        dataReceivingView.StartLogChanged += DataReceivingView_StartLogChanged;
    }

    private async void ComMainForm_Load(object? sender, EventArgs e)
    {
        connectionListView.Enabled = false;
        comPortSettingsView.Enabled = false;

        try
        {
            // Load or create JSON configuration and initialize COM connections.
            await _configurationManager.LoadAsync(_configurationFile);

            dataReceivingView.SetShowTimeStamp(_configurationManager.ShowTimeLog);

            // Initialize connection controller.
            _connectionController = new ComConnectionController(_configurationManager);

            // Bind connection list to controller.
            connectionListView.SetConnections(ConnectionController.Connections);

            // Disable settings until a connection is selected.
            comPortSettingsView.Enabled = false;

            // Register existing connections with the controller.
            foreach (ComConnectionConfiguration item in _configurationManager.Connections)
            {
                IComPortService connection =
                    _configurationManager.GetConnection(item.ConnectionId)
                    ?? throw new InvalidOperationException(
                        $"Connection '{item.ConnectionId}' was not found.");

                ConnectionController.RegisterConnection(connection, item.ComPort, item.Commands);
            }
            // Enable user interaction after initialization succeeds.
            connectionListView.Enabled = true;
            _connectionController.DataReceived += ConnectionController_DataReceived;
            _connectionController.MessageReceived += ConnectionController_MessageReceived;

            // Initialize an independent log file service for each connection.
            foreach (ConnectionViewModel viewModel in ConnectionController.Connections)
            {
                viewModel.InitializeLog(AppContext.BaseDirectory);
            }
        }
        catch (Exception ex)
        {
            MessageBox.Show(
                ex.Message,
                "Configuration Error, this caused application cannot continue.",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error);

            Close();
        }
    }

    private void ComMainForm_FormClosed(object? sender, FormClosedEventArgs e)
    {
        _selectedConnection?.PropertyChanged -= SelectedConnection_PropertyChanged;
        _selectedConnection = null;

        _connectionController?.Dispose();
        _connectionController = null;
    }


    //  ----------------------------------------------------------------------------------------
    private async void ConnectionListView_AddConnectionRequested(object? sender, EventArgs e)
    {
        using AddConnectionForm form = new();

        if (form.ShowDialog(this) != DialogResult.OK)
            return;

        try
        {
            ConnectionViewModel connection =
                await ConnectionController.CreateConnectionAsync(form.ConnectionId, form.Settings);
            // Select the newly created connection.
            connectionListView.SelectConnection(connection);
        }
        catch (Exception ex)
        {
            MessageBox.Show(
                ex.Message,
                "Add Connection Error",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error);
        }
    }

    private async void ConnectionListView_RemoveConnectionRequested(object? sender, ConnectionViewModel? connection)
    {
        if (connection is null)
            return;

        DialogResult result = MessageBox.Show(
            $"Are you sure you want to remove '{connection.ConnectionId}'?",
            "Remove Connection",
            MessageBoxButtons.YesNo,
            MessageBoxIcon.Warning);

        if (result != DialogResult.Yes)
            return;

        try
        {
            await ConnectionController.RemoveConnectionAsync(connection.ConnectionId);

            // Clear the previous selection.
            _selectedConnection?.PropertyChanged -= SelectedConnection_PropertyChanged;
            _selectedConnection = null;
            comPortSettingsView.Enabled = false;
        }
        catch (Exception ex)
        {
            MessageBox.Show(
                ex.Message,
                "Remove Connection Error",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error);
        }
    }

    private void ConnectionListView_SelectionChanged(object? sender, ConnectionViewModel? e)
    {
        _selectedConnection?.PropertyChanged -= SelectedConnection_PropertyChanged;

        _selectedConnection = e;
        dataReceivingView.Clear();

        if (_selectedConnection is null)
        {
            comPortSettingsView.Enabled = false;

            dataSendingView.SetCommands([]);
            dataSendingView.SetCommunicationMode(CommunicationMode.Text);
            dataSendingView.Enabled = false;

            dataReceivingView.SetLogFilePath(string.Empty);
            dataReceivingView.SetStartLog(false);
            return;
        }

        _selectedConnection.PropertyChanged += SelectedConnection_PropertyChanged;

        comPortSettingsView.Enabled = true;
        comPortSettingsView.BindSettings(_selectedConnection.Settings);
        comPortSettingsView.SetConnectionState(_selectedConnection.State);

        dataSendingView.ClearCommandText();
        dataSendingView.SetCommands(_selectedConnection.Commands);
        dataSendingView.SetCommunicationMode(_selectedConnection.Settings.CommunicationMode);
        dataSendingView.Enabled = true;

        // Restore logging settings for the selected connection.
        dataReceivingView.SetLogFilePath(_selectedConnection.LogFilePath);
        dataReceivingView.SetStartLog(_selectedConnection.StartLog);

        // Display previously received data for the selected connection.
        //dataReceivingView.RefreshData(_selectedConnection.ReceivedData);
        dataReceivingView.RefreshMessages(_selectedConnection.ReceivedMessages, _configurationManager.ShowTimeLog);
    }

    private void DataReceivingView_ClearRequested(object? sender, EventArgs e)
    {
        _selectedConnection?.ClearReceivedData();
    }

    private async void DataReceivingView_ShowTimeStampChanged(object? sender, bool showTimeStamp)
    {
        try
        {
            await _configurationManager.UpdateShowTimeLogAsync(showTimeStamp);

            if (_selectedConnection is not null)
            {
                dataReceivingView.RefreshMessages(
                    _selectedConnection.ReceivedMessages,
                    _configurationManager.ShowTimeLog);
            }
        }
        catch (Exception ex)
        {
            MessageBox.Show(
                ex.Message,
                "Configuration Error",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error);

            dataReceivingView.SetShowTimeStamp(_configurationManager.ShowTimeLog);
        }
    }


    //  ----------------------------------------------------------------------------------------
    private async void ComPortSettingsView_ConnectRequested(object? sender, EventArgs e)
    {
        ConnectionViewModel? selected = connectionListView.SelectedConnection;

        if (selected is null)
            return;

        try
        {
            // Apply the latest settings and replace the connection if necessary.
            await ConnectionController.UpdateConnectionAsync(selected.ConnectionId);
            // Open the updated connection.
            await ConnectionController.OpenConnectionAsync(selected.ConnectionId);
        }
        catch (Exception ex)
        {
            MessageBox.Show(
                ex.Message,
                "Connection Error",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error);
        }
    }

    private async void ComPortSettingsView_DisconnectRequested(object? sender, EventArgs e)
    {
        ConnectionViewModel? selected = connectionListView.SelectedConnection;

        if (selected is null)
            return;

        try
        {
            await ConnectionController.CloseConnectionAsync(selected.ConnectionId);
        }
        catch (Exception ex)
        {
            MessageBox.Show(
                ex.Message,
                "Disconnection Error",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error);
        }
    }

    private async void ComPortSettingsView_ApplySettingsRequested(object? sender, EventArgs e)
    {
        ConnectionViewModel? selected = connectionListView.SelectedConnection;

        if (selected is null)
            return;

        try
        {
            selected.Settings.CommunicationMode = dataSendingView.SelectedCommunicationMode;

            string command = dataSendingView.CommandText;

            if (!string.IsNullOrWhiteSpace(command) &&
                !selected.Commands.Contains(command, StringComparer.OrdinalIgnoreCase))
            {
                selected.Commands.Add(command);
            }

            await ConnectionController.UpdateConnectionAsync(selected.ConnectionId);

            MessageBox.Show(
                "Connection settings saved successfully.",
                "Settings Saved",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);
        }
        catch (Exception ex)
        {
            MessageBox.Show(
                ex.Message,
                "Settings Error",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error);
        }
        finally
        {
            ConnectionController.RestoreConnectionSettings(selected.ConnectionId);

            comPortSettingsView.BindSettings(selected.Settings);
            comPortSettingsView.SetConnectionState(selected.State);
            dataSendingView.SetCommunicationMode(selected.Settings.CommunicationMode);
            dataSendingView.SetCommands(selected.Commands);
            dataSendingView.ClearCommandText();
        }
    }

    private void SelectedConnection_PropertyChanged(object? sender, PropertyChangedEventArgs e)
    {
        if (e.PropertyName == nameof(ConnectionViewModel.State) &&
            _selectedConnection is not null)
        {
            comPortSettingsView.SetConnectionState(_selectedConnection.State);
        }
    }


    //  ----------------------------------------------------------------------------------------
    private void ConnectionController_DataReceived(object? sender, ComDataReceivedEventArgs e)
    {
        if (sender is not IComPortService connection)
            return;

        ConnectionViewModel? viewModel = ConnectionController.Connections
            .FirstOrDefault(x => x.ConnectionId == connection.ConnectionId);

        if (viewModel is null)
            return;

        // Store raw received bytes for this connection.
        viewModel.AddReceivedData(e.Data);

        ConnectionDataReceived?.Invoke(
            this,
            new ComConnectionDataReceivedEventArgs(
                connection.ConnectionId,
                e.Data,
                e.Timestamp));
    }

    private void ConnectionController_MessageReceived(object? sender, ComMessageReceivedEventArgs e)
    {
        if (sender is not IComPortService connection)
            return;

        ConnectionViewModel? viewModel = ConnectionController.Connections
            .FirstOrDefault(x => x.ConnectionId == connection.ConnectionId);

        if (viewModel is null)
            return;

        // Store the complete received message and its timestamp.
        viewModel.AddReceivedMessage(e.Data, e.Timestamp);

        // Append the complete received message to this connection's log.
        viewModel.AppendLog(e.Data, e.Timestamp, _receiveMode);

        // Update the visible display only when this connection is selected.
        if (_selectedConnection?.ConnectionId == connection.ConnectionId)
        {
            dataReceivingView.RefreshMessages(
                viewModel.ReceivedMessages,
                _configurationManager.ShowTimeLog);
        }

        ConnectionMessageReceived?.Invoke(
            this,
            new ComConnectionMessageReceivedEventArgs(
                connection.ConnectionId,
                e.Data,
                e.Timestamp));
    }

    private async void DataSendingView_SendRequested(object? sender, EventArgs e)
    {
        if (_selectedConnection is null)
            return;

        if (_selectedConnection.State != ComConnectionState.Open)
        {
            MessageBox.Show(
                "Please connect before sending data.",
                "Connection Not Open",
                MessageBoxButtons.OK,
                MessageBoxIcon.Warning);
            return;
        }

        try
        {
            switch (dataSendingView.SelectedCommunicationMode)
            {
                case CommunicationMode.Text:
                    string text = dataSendingView.SendText;

                    if (string.IsNullOrWhiteSpace(text))
                        return;

                    await ConnectionController.SendTextAsync(_selectedConnection.ConnectionId, text);
                    break;

                case CommunicationMode.Hex:
                    byte[] bytes = dataSendingView.SendBytes;

                    if (bytes.Length == 0)
                        return;

                    await ConnectionController.SendAsync(_selectedConnection.ConnectionId, bytes);
                    break;

                case CommunicationMode.Binary:
                    byte[] binaryBytes = dataSendingView.SendBinaryBytes;

                    if (binaryBytes.Length == 0)
                        return;

                    await ConnectionController.SendAsync(_selectedConnection.ConnectionId, binaryBytes);
                    break;

                default:
                    throw new InvalidOperationException("Unsupported communication mode.");
            }

            if (dataSendingView.IsClearAfterSend)
                dataSendingView.ClearInput();
        }
        catch (Exception ex)
        {
            MessageBox.Show(
                ex.Message,
                "Send Error",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error);
        }
    }

    private void DataReceivingView_ReceiveModeChanged(object? sender, EventArgs e)
    {
        // Keep the current receive mode for background logging.
        _receiveMode = dataReceivingView.ReceiveMode;

        if (_selectedConnection is null)
            return;

        dataReceivingView.RefreshMessages(
            _selectedConnection.ReceivedMessages,
            _configurationManager.ShowTimeLog);
    }

    private void ComPortSettingsView_SizeChanged(object sender, EventArgs e)
    {
        int heightDifference = comPortSettingsView.Height - _previousSettingsHeight;

        if (heightDifference != 0)
        {
            ClientSize = new Size(
                ClientSize.Width,
                ClientSize.Height + heightDifference);

            _previousSettingsHeight = comPortSettingsView.Height;
        }
    }


    //  ----------------------------------------------------------------------------------------
    private void DataReceivingView_CopyLogFileRequested(object? sender, EventArgs e)
    {
        if (_selectedConnection is null)
            return;

        string logFilePath = _selectedConnection.LogFilePath;

        if (string.IsNullOrWhiteSpace(logFilePath))
            return;

        if (InvokeRequired)
        {
            BeginInvoke(() => Clipboard.SetText(logFilePath));
            return;
        }

        Clipboard.SetText(logFilePath);
    }

    private void DataReceivingView_NewLogRequested(object? sender, EventArgs e)
    {
        if (_selectedConnection is null)
            return;

        _selectedConnection.CreateNewLog();

        dataReceivingView.SetLogFilePath(_selectedConnection.LogFilePath);
    }

    private void DataReceivingView_StartLogChanged(object? sender, bool enabled)
    {
        if (_selectedConnection is null)
            return;

        _selectedConnection.StartLog = enabled;
    }


    //  ----------------------------------------------------------------------------------------
}
