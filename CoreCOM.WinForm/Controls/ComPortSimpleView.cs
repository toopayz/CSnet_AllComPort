using CoreCOM.Models;
using System.IO.Ports;
using CoreCOM.Enums;

namespace CoreCOM.WinForm.Controls;

public partial class ComPortSimpleView : UserControl
{
    private bool _isBinding;

    public ComPortSettings? Settings
    {
        get; private set;
    }

    public event EventHandler? ConnectRequested;
    public event EventHandler? DisconnectRequested;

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

        cboComPort.SelectedIndexChanged += (_, _) =>
        {
            if (!_isBinding && Settings is not null &&
                cboComPort.SelectedItem is string portName)
            {
                Settings.PortName = portName;
            }
        };

        cboBaudRate.SelectedIndexChanged += (_, _) =>
        {
            if (!_isBinding && Settings is not null &&
                cboBaudRate.SelectedItem is int baudRate)
            {
                Settings.BaudRate = baudRate;
            }
        };
    }

    public void BindSettings(ComPortSettings settings)
    {
        ArgumentNullException.ThrowIfNull(settings);

        _isBinding = true;

        try
        {
            Settings = settings;
            cboComPort.Items.Clear();

            string[] availablePorts = SerialPort.GetPortNames();

            foreach (string port in availablePorts.Order())
            {
                cboComPort.Items.Add(port);
            }

            // Keep the configured port visible even if it is unavailable.
            if (!cboComPort.Items.Contains(settings.PortName))
                cboComPort.Items.Add(settings.PortName);

            cboComPort.SelectedItem = settings.PortName;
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

        bool canEditSettings = state is ComConnectionState.Closed
                                     or ComConnectionState.Faulted;

        btnConnect.Enabled = canEditSettings;
        btnDisconnect.Enabled = state == ComConnectionState.Open;
        cboComPort.Enabled = canEditSettings;
        cboBaudRate.Enabled = canEditSettings;
    }
}
