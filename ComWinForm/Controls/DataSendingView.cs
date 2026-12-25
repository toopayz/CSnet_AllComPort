using ComCore.Enums;

namespace ComWinForm.Controls;

public partial class DataSendingView : UserControl
{
    public event EventHandler? SendRequested;
    public string SendText => txtSendData.Text;
    public string CommandText => cboCommands.Text.Trim();
    public bool IsClearAfterSend => chkClearSend.Checked;

    public byte[] SendBytes
    {
        get
        {
            string hex = string.Concat(txtSendData.Text.Where(c => !char.IsWhiteSpace(c)));

            try
            {
                return Convert.FromHexString(hex);
            }
            catch (FormatException)
            {
                throw new FormatException("Invalid hexadecimal input. Enter complete pairs of hexadecimal characters.");
            }
        }
    }

    public byte[] SendBinaryBytes
    {
        get
        {
            string input = txtSendData.Text.Trim();

            if (string.IsNullOrWhiteSpace(input))
                return [];

            string[] values = input.Split([' ', ',', '\t', '\r', '\n'],
                StringSplitOptions.RemoveEmptyEntries);

            byte[] bytes = new byte[values.Length];

            for (int i = 0; i < values.Length; i++)
            {
                if (!byte.TryParse(values[i], out bytes[i]))
                {
                    throw new FormatException(
                        $"Invalid byte value '{values[i]}'. Values must be between 0 and 255.");
                }
            }

            return bytes;
        }
    }

    public CommunicationMode SelectedCommunicationMode =>
        cboCommunicationMode.SelectedItem is CommunicationMode mode
        ? mode
        : throw new InvalidOperationException("No communication mode is selected.");

    //  ----------------------------------------------------------------------------------------
    public DataSendingView()
    {
        InitializeComponent();

        btnSend.Click += (_, _) =>
        {
            SendRequested?.Invoke(this, EventArgs.Empty);

            txtSendData.Focus();
            txtSendData.SelectAll();
        };

        cboCommands.SelectedIndexChanged += (_, _) =>
        {
            if (cboCommands.SelectedItem is string command)
                txtSendData.Text = command;
        };

    }

    public void SetCommands(IEnumerable<string> commands)
    {
        ArgumentNullException.ThrowIfNull(commands);

        cboCommands.Items.Clear();

        foreach (string command in commands)
            cboCommands.Items.Add(command);
    }

    public void SetCommunicationMode(CommunicationMode mode)
    {
        cboCommunicationMode.Items.Clear();
        foreach (CommunicationMode item in Enum.GetValues<CommunicationMode>())
        {
            cboCommunicationMode.Items.Add(item);
        }
        cboCommunicationMode.SelectedItem = mode;
    }

    public void ClearInput()
    {
        txtSendData.Clear();
        txtSendData.Focus();
    }

    public void ClearCommandText()
    {
        cboCommands.SelectedIndex = -1;
        cboCommands.Text = string.Empty;
    }


    //  ----------------------------------------------------------------------------------------
}


