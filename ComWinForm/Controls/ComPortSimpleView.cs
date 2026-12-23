using ComCore.Models;
using System.IO.Ports;
using ComCore.Enums;

namespace ComWinForm.Controls;

public partial class ComPortSimpleView : UserControl
{
    //  ------------------------------------------------------------------------------------------------
    private bool _isBinding;
    private bool _canEditSettings = true;
    private readonly System.Windows.Forms.Timer _portRefreshTimer;


    //  ------------------------------------------------------------------------------------------------
    public ComPortSettings? Settings { get; private set; }
    public event EventHandler? ConnectRequested;
    public event EventHandler? DisconnectRequested;


    //  ------------------------------------------------------------------------------------------------
    public ComPortSimpleView()
    {
        InitializeComponent();

        cboBaudRate.Items.AddRange(
        [
            1200, 2400, 4800, 9600, 19200,
            38400, 57600, 115200, 230400
        ]);

        btnConnect.Click += (_, _) =>
            ConnectRequested?.Invoke(this, EventArgs.Empty);

        btnDisconnect.Click += (_, _) =>
            DisconnectRequested?.Invoke(this, EventArgs.Empty);

        _portRefreshTimer = new System.Windows.Forms.Timer
        {
            Interval = 2000
        };

        _portRefreshTimer.Tick += (_, _) => RefreshAvailablePorts();
        _portRefreshTimer.Start();

        Disposed += (_, _) => _portRefreshTimer.Dispose();
    }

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
                    $"Configured port {configuredPort} is not currently detected. " +
                    "Select an available port.";
            }
        }
        finally
        {
            _isBinding = false;
        }

        UpdateConnectButtonState();
    }


    //  ------------------------------------------------------------------------------------------------
    private void CboComPort_SelectedIndexChanged(object sender, EventArgs e)
    {
        if (!_isBinding && Settings is not null &&
            cboComPort.SelectedItem is string portName)
        {
            Settings.PortName = portName;
            lblPortAvailability.Text = string.Empty;
            UpdateConnectButtonState();
        }

    }

    private void CboBaudRate_SelectedIndexChanged(object sender, EventArgs e)
    {
        if (!_isBinding && Settings is not null &&
            cboBaudRate.SelectedItem is int baudRate)
        {
            Settings.BaudRate = baudRate;
        }
    }

    public void BindSettings(ComPortSettings settings)
    {
        ArgumentNullException.ThrowIfNull(settings);
        Settings = settings;
        RefreshAvailablePorts();
        _isBinding = true;

        try
        {
            cboBaudRate.SelectedItem = settings.BaudRate;
        }
        finally
        {
            _isBinding = false;
        }
    }

    public void SetConnectionState(ComConnectionState state)
    {
        lblConnectionStatus.Text = $"Status : {state}";

        _canEditSettings = state is ComConnectionState.Closed
                                or ComConnectionState.Faulted;

        btnDisconnect.Enabled = state == ComConnectionState.Open;

        cboComPort.Enabled = _canEditSettings;
        cboBaudRate.Enabled = _canEditSettings;

        UpdateConnectButtonState();
    }

    private void UpdateConnectButtonState()
    {
        btnConnect.Enabled = _canEditSettings && cboComPort.SelectedIndex >= 0;
    }

    //  ------------------------------------------------------------------------------------------------
}


