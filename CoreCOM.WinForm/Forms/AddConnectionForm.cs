using CoreCOM.Models;

namespace CoreCOM.WinForm.Forms;

public partial class AddConnectionForm : Form
{
    public string ConnectionId => txtConnectionId.Text.Trim();

    public ComPortSettings Settings => new()
    {
        PortName = cmbComPort.Text,
        BaudRate = int.Parse(cmbBaudRate.Text)
    };

    public AddConnectionForm()
    {
        InitializeComponent();

        LoadAvailablePorts();
        LoadBaudRates();

        btnCancel.Click += (_, _) => DialogResult = DialogResult.Cancel;
    }

    private void LoadAvailablePorts()
    {
        cmbComPort.Items.AddRange(
            System.IO.Ports.SerialPort.GetPortNames()
                .Order()
                .Cast<object>()
                .ToArray());

        if (cmbComPort.Items.Count > 0)
            cmbComPort.SelectedIndex = 0;
    }

    private void LoadBaudRates()
    {
        cmbBaudRate.Items.AddRange(
        [
            "1200", "2400", "4800", "9600",
            "19200", "38400", "57600", "115200"
        ]);

        cmbBaudRate.SelectedItem = "9600";
    }

    private void BtnAdd_Click(object? sender, EventArgs e)
    {
        if (string.IsNullOrWhiteSpace(ConnectionId))
        {
            MessageBox.Show(
                "Please enter a Connection ID.",
                "Validation",
                MessageBoxButtons.OK,
                MessageBoxIcon.Warning);

            txtConnectionId.Focus();
            return;
        }

        if (cmbComPort.SelectedIndex < 0)
        {
            MessageBox.Show(
                "No COM port is selected. Please select an available COM port.",
                "Validation",
                MessageBoxButtons.OK,
                MessageBoxIcon.Warning);

            return;
        }

        if (cmbBaudRate.SelectedIndex < 0)
            return;

        DialogResult = DialogResult.OK;
        Close();
    }
}