using System.Data;
using System.IO.Ports;
using ComCore.Enums;
using ComCore.Models;

namespace ComWinForm.Controls;

public partial class ComPortSettingsView : UserControl
{
    //  ----------------------------------------------------------------------------------------
    private bool _isBinding;
    private bool _canEditSettings = true;
    private readonly System.Windows.Forms.Timer _portRefreshTimer;
    private readonly ComPortDetailedView _detailedView;
    private ComConnectionState _connectionState = ComConnectionState.Closed;


    //  ----------------------------------------------------------------------------------------
    public ComPortSettings? Settings
    {
        get; private set;
    }
    public event EventHandler? ConnectRequested;
    public event EventHandler? DisconnectRequested;
    public event EventHandler? ApplySettingsRequested;


    //  ----------------------------------------------------------------------------------------
    public ComPortSettingsView()
    {
        InitializeComponent();

        cboBaudRate.Items.AddRange(
        [
            1200, 2400, 4800, 9600, 19200,
            38400, 57600, 115200, 230400
        ]);

        _detailedView = new ComPortDetailedView
        {
            Dock = DockStyle.Top,
            AutoSize = true,
            Visible = false
        };

        pnlSettingsHost.Controls.Add(_detailedView);

        btnApplySettings.Click += (_, _) => ApplySettingsRequested?.Invoke(this, EventArgs.Empty);
        chkDetailView.CheckedChanged += (_, _) => UpdateDetailedViewVisibility();
        btnConnection.Click += (_, _) =>
        {
            if (_connectionState == ComConnectionState.Open)
            {
                DisconnectRequested?.Invoke(this, EventArgs.Empty);
            }
            else
            {
                ConnectRequested?.Invoke(this, EventArgs.Empty);
            }
        };

        _portRefreshTimer = new System.Windows.Forms.Timer
        {
            Interval = 2000
        };
        _portRefreshTimer.Tick += (_, _) => RefreshAvailablePorts();
        _portRefreshTimer.Start();

        Disposed += (_, _) => _portRefreshTimer.Dispose();

        UpdateDetailedViewVisibility();
    }


    //  ----------------------------------------------------------------------------------------
    private void RefreshAvailablePorts()
    {
        if (Settings is null)
            return;

        string[] availablePorts = [.. SerialPort.GetPortNames().Order()];
        _isBinding = true;

        try
        {
            string configuredPort = Settings.PortName;

            cboComPort.Items.Clear();
            cboComPort.Items.AddRange(availablePorts);

            if (availablePorts.Contains(configuredPort))
            {
                cboComPort.SelectedItem = configuredPort;
                lblPortAvailability.Text = string.Empty;
            }
            else
            {
                cboComPort.SelectedIndex = -1;
                lblPortAvailability.Text =
                    $"Port {configuredPort} is not detected. " +
                    "Select available port.";
            }
        }
        finally
        {
            _isBinding = false;
        }

        UpdateConnectButtonState();
    }

    private void CboComPort_SelectedIndexChanged(object sender, EventArgs e)
    {
        if (!_isBinding &&
            Settings is not null &&
            cboComPort.SelectedItem is string portName)
        {
            Settings.PortName = portName;
            lblPortAvailability.Text = string.Empty;

            UpdateConnectButtonState();
        }
    }

    private void CboBaudRate_SelectedIndexChanged(object sender, EventArgs e)
    {
        if (!_isBinding &&
            Settings is not null &&
            cboBaudRate.SelectedItem is int baudRate)
        {
            Settings.BaudRate = baudRate;
        }
    }

    public void BindSettings(ComPortSettings settings)
    {
        ArgumentNullException.ThrowIfNull(settings);

        Settings = settings;
        _isBinding = true;
        RefreshAvailablePorts();

        try
        {
            cboBaudRate.SelectedItem = settings.BaudRate;
        }
        finally
        {
            _isBinding = false;
        }

        _detailedView.BindSettings(settings);
    }

    public void SetConnectionState(ComConnectionState state)
    {
        _connectionState = state;
        lblConnectionStatus.Text = $"Status : {state}";

        _canEditSettings =
            state is ComConnectionState.Closed
                or ComConnectionState.Faulted;

        cboComPort.Enabled = _canEditSettings;
        cboBaudRate.Enabled = _canEditSettings;

        switch (state)
        {
            case ComConnectionState.Closed:
            case ComConnectionState.Faulted:
                btnConnection.Text = "is DisConnected";
                btnConnection.BackColor = Color.LightCoral;
                btnConnection.Enabled = cboComPort.SelectedIndex >= 0;
                break;

            case ComConnectionState.Open:
                btnConnection.Text = "is Connected";
                btnConnection.BackColor = Color.LightGreen;
                btnConnection.Enabled = true;
                break;

            case ComConnectionState.Opening:
                btnConnection.Text = "Connecting...";
                btnConnection.BackColor = Color.LightGray;
                btnConnection.Enabled = false;
                break;

            case ComConnectionState.Closing:
                btnConnection.Text = "Disconnecting...";
                btnConnection.BackColor = Color.LightGray;
                btnConnection.Enabled = false;
                break;
        }

        _detailedView.SetConnectionState(state);
    }

    private void UpdateConnectButtonState()
    {
        if (_connectionState is ComConnectionState.Closed
            or ComConnectionState.Faulted)
        {
            btnConnection.Enabled = _canEditSettings && cboComPort.SelectedIndex >= 0;
        }
    }

    private void UpdateDetailedViewVisibility()
    {
        bool showDetails = chkDetailView.Checked;

        pnlSettingsHost.Visible = showDetails;
        pnlSettingsHost.Controls.Clear();

        if (showDetails)
        {
            pnlSettingsHost.Controls.Add(_detailedView);
        }

        _detailedView.Visible = showDetails;

        PerformLayout();
    }


    //  ----------------------------------------------------------------------------------------
}
