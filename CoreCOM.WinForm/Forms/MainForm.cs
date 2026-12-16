using System.ComponentModel;
using CoreCOM.Interfaces;
using CoreCOM.WinForm.Models;
using CoreCOM.WinForm.Services;

namespace CoreCOM.WinForm;

public partial class MainForm : Form
{
    //  ----------------------------------------------------------------------------------------
    private readonly IComConnectionManager _connectionManager;
    private ComConnectionController? _connectionController;
    private ComConnectionController ConnectionController => _connectionController
        ?? throw new InvalidOperationException("Connection controller has not been initialized.");
    private ConnectionViewModel? _selectedConnection;

    //  ----------------------------------------------------------------------------------------
    public MainForm(IComConnectionManager connectionManager)
    {
        ArgumentNullException.ThrowIfNull(connectionManager);
        _connectionManager = connectionManager;
        InitializeComponent();
    }

    private void MainForm_Load(object? sender, EventArgs e)
    {
        _connectionController = new ComConnectionController(_connectionManager);
        connectionListView.SetConnections(ConnectionController.Connections);
        comPortSettingsView.Enabled = false;
    }

    private void MainForm_FormClosed(object? sender, FormClosedEventArgs e)
    {
        _selectedConnection?.PropertyChanged -= SelectedConnection_PropertyChanged;
        _selectedConnection = null;

        _connectionController?.Dispose();
        _connectionController = null;
    }

    private void ConnectionListView_SelectionChanged(object? sender, ConnectionViewModel? e)
    {
        if (_selectedConnection is not null)
            _selectedConnection.PropertyChanged -= SelectedConnection_PropertyChanged;

        _selectedConnection = e;

        if (_selectedConnection is null)
        {
            comPortSettingsView.Enabled = false;
            return;
        }

        _selectedConnection.PropertyChanged += SelectedConnection_PropertyChanged;

        comPortSettingsView.Enabled = true;
        comPortSettingsView.BindSettings(_selectedConnection.Settings);
        comPortSettingsView.SetConnectionState(_selectedConnection.State);
    }

    private async void ComPortSettingsView_ConnectRequested(object? sender, EventArgs e)
    {
        ConnectionViewModel? selected = connectionListView.SelectedConnection;

        if (selected is null)
            return;

        try
        {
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

    private void SelectedConnection_PropertyChanged(object? sender, PropertyChangedEventArgs e)
    {
        if (e.PropertyName == nameof(ConnectionViewModel.State) &&
            _selectedConnection is not null)
        {
            comPortSettingsView.SetConnectionState(_selectedConnection.State);
        }
    }


}