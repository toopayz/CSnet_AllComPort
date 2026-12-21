namespace CoreCOM.WinForm.Controls;

public partial class DataReceivingView : UserControl
{
    private string SelectedReceiveMode => cboReceiveMode.SelectedItem?.ToString() ?? "ASCII";

    public DataReceivingView()
    {
        InitializeComponent();
        cboReceiveMode.SelectedIndex = 0; // Default to ASCII mode
    }

    private void BtnClearReceived_Click(object sender, EventArgs e)
    {
        Clear();
    }

    public void AppendMessage(string message)
    {
        ArgumentNullException.ThrowIfNull(message);

        rtbReceivedData.AppendText(message + Environment.NewLine);
        rtbReceivedData.SelectionStart = rtbReceivedData.TextLength;
        rtbReceivedData.ScrollToCaret();

        lblActivityStatus.Text = $"Last received: {DateTime.Now:T}";
    }

    public void Clear()
    {
        rtbReceivedData.Clear();
        lblActivityStatus.Text = "Ready";
    }

    public void AppendData(byte[] data)
    {
        ArgumentNullException.ThrowIfNull(data);

        string displayText = SelectedReceiveMode switch
        {
            "ASCII" => System.Text.Encoding.ASCII.GetString(data),
            "Hex" => Convert.ToHexString(data)
                .Chunk(2)
                .Select(x => new string(x))
                .Aggregate((a, b) => $"{a} {b}"),
            _ => throw new InvalidOperationException("Unsupported receive display mode.")
        };

        rtbReceivedData.AppendText(displayText);

        rtbReceivedData.SelectionStart = rtbReceivedData.TextLength;
        rtbReceivedData.ScrollToCaret();

        lblActivityStatus.Text = $"Last received: {DateTime.Now:T}";
    }


}
