using System.ComponentModel;
using CoreCOM.Configuration;
using CoreCOM.Interfaces;
using CoreCOM.WinForm.Configuration;
using CoreCOM.WinForm.Forms;
using CoreCOM.WinForm.Models;
using CoreCOM.WinForm.Services;

namespace CoreCOM.WinForm;

public partial class MainForm : Form
{
    //  ----------------------------------------------------------------------------------------
    private readonly IComConfigurationManager _configurationManager;
    private ConnectionViewModel? _selectedConnection;
    private ComConnectionController? _connectionController;

    private ComConnectionController ConnectionController => _connectionController
        ?? throw new InvalidOperationException("Connection controller has not been initialized.");


    //  ----------------------------------------------------------------------------------------
    public MainForm(IComConfigurationManager configurationManager)
    {
        ArgumentNullException.ThrowIfNull(configurationManager);
        _configurationManager = configurationManager;

        InitializeComponent();

        comPortSettingsView.ApplySettingsRequested += ComPortSettingsView_ApplySettingsRequested;
        connectionListView.AddConnectionRequested += ConnectionListView_AddConnectionRequested;
        connectionListView.RemoveConnectionRequested += ConnectionListView_RemoveConnectionRequested;
    }
    
    private async void MainForm_Load(object? sender, EventArgs e)
    {
        try
        {
            // Load or create JSON configuration and initialize COM connections.
            await _configurationManager.LoadAsync(AppConfigurationPaths.ConfigurationFile);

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
        }
        catch (Exception ex)
        {
            MessageBox.Show(
                ex.Message,
                "Configuration Error",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error);
        }
    }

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


    //  ----------------------------------------------------------------------------------------
    private void MainForm_FormClosed(object? sender, FormClosedEventArgs e)
    {
        _selectedConnection?.PropertyChanged -= SelectedConnection_PropertyChanged;
        _selectedConnection = null;

        _connectionController?.Dispose();
        _connectionController = null;
    }

    private void ConnectionListView_SelectionChanged(object? sender, ConnectionViewModel? e)
    {
        _selectedConnection?.PropertyChanged -= SelectedConnection_PropertyChanged;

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

    private async void ComPortSettingsView_ApplySettingsRequested(object? sender, EventArgs e)
    {
        ConnectionViewModel? selected = connectionListView.SelectedConnection;

        if (selected is null)
            return;

        try
        {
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