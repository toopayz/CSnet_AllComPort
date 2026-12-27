using ComWinForm.Models;

namespace ComWinForm.Controls;

public partial class DataReceivingView : UserControl
{
    //  ------------------------------------------------------------------------------------------------
    private string SelectedReceiveMode => cboReceiveMode.SelectedItem?.ToString() ?? "ASCII";


    //  ------------------------------------------------------------------------------------------------
    public string ReceiveMode => SelectedReceiveMode;
    public event EventHandler? ClearRequested;
    public event EventHandler? ReceiveModeChanged;
    public event EventHandler<bool>? ShowTimeStampChanged;
    public event EventHandler? CopyLogFileRequested;
    public event EventHandler? NewLogRequested;
    public event EventHandler<bool>? StartLogChanged;


    //  ------------------------------------------------------------------------------------------------
    public DataReceivingView()
    {
        InitializeComponent();
        cboReceiveMode.SelectedIndex = 0; // Default to ASCII mode
    }


    //  ----------------------------------------------------------------------------------------
    private void BtnClearReceived_Click(object sender, EventArgs e)
    {
        Clear();
        ClearRequested?.Invoke(this, EventArgs.Empty);
    }

    private void ChkShowTimeStamp_CheckedChanged(object sender, EventArgs e)
    {
        ShowTimeStampChanged?.Invoke(this, chkShowTimeStamp.Checked);
    }

    private void CboReceiveMode_SelectedIndexChanged(object sender, EventArgs e)
    {
        ReceiveModeChanged?.Invoke(this, EventArgs.Empty);
    }

    private void BtnCopyFilename_Click(object? sender, EventArgs e)
    {
        CopyLogFileRequested?.Invoke(this, EventArgs.Empty);
    }

    private void BtnNewLog_Click(object? sender, EventArgs e)
    {
        NewLogRequested?.Invoke(this, EventArgs.Empty);
    }

    private void ChkEnableLog_CheckedChanged(object? sender, EventArgs e)
    {
        StartLogChanged?.Invoke(this, chkEnableLog.Checked);
    }


    //  ----------------------------------------------------------------------------------------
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
            "Hex" => string.Join(" ", data.Select(x => x.ToString("X2"))),
            _ => throw new InvalidOperationException(
                "Unsupported receive display mode.")
        };

        if (SelectedReceiveMode == "Hex" &&
            rtbReceivedData.TextLength > 0 &&
            displayText.Length > 0)
        {
            rtbReceivedData.AppendText(Environment.NewLine);
        }

        rtbReceivedData.AppendText(displayText);
        rtbReceivedData.SelectionStart = rtbReceivedData.TextLength;
        rtbReceivedData.ScrollToCaret();

        lblActivityStatus.Text = $"Last received: {DateTime.Now:T}";
    }

    public void RefreshData(IEnumerable<byte[]> receivedData)
    {
        ArgumentNullException.ThrowIfNull(receivedData);

        byte[] allData = [.. receivedData.SelectMany(x => x)];

        rtbReceivedData.Clear();

        if (allData.Length == 0)
            return;

        string displayText;

        if (SelectedReceiveMode == "ASCII")
        {
            displayText = System.Text.Encoding.ASCII.GetString(allData);
        }
        else if (SelectedReceiveMode == "Hex")
        {
            System.Text.StringBuilder builder = new();

            bool previousWasCR = false;
            bool hasByteOnCurrentLine = false;

            foreach (byte value in allData)
            {
                if (value == 0x0D || value == 0x0A)
                {
                    if (value == 0x0A && previousWasCR)
                    {
                        previousWasCR = false;
                        continue;
                    }

                    builder.Append(Environment.NewLine);
                    hasByteOnCurrentLine = false;
                    previousWasCR = value == 0x0D;
                    continue;
                }

                previousWasCR = false;

                if (hasByteOnCurrentLine)
                    builder.Append(' ');

                builder.Append(value.ToString("X2"));
                hasByteOnCurrentLine = true;
            }

            displayText = builder.ToString();
        }
        else
        {
            throw new InvalidOperationException("Unsupported receive display mode.");
        }

        rtbReceivedData.AppendText(displayText);
        rtbReceivedData.SelectionStart = rtbReceivedData.TextLength;
        rtbReceivedData.ScrollToCaret();

        lblActivityStatus.Text = $"Last received: {DateTime.Now:T}";
    }

    public void RefreshMessages(IEnumerable<ReceivedMessageViewModel> receivedMessages, bool showTimeLog)
    {
        ArgumentNullException.ThrowIfNull(receivedMessages);

        rtbReceivedData.Clear();
        foreach (ReceivedMessageViewModel message in receivedMessages)
        {
            string displayText = SelectedReceiveMode switch
            {
                "ASCII" => System.Text.Encoding.ASCII.GetString(message.Data),
                "Hex" => string.Join(" ", message.Data.Select(x => x.ToString("X2"))),
                _ => throw new InvalidOperationException("Unsupported receive display mode.")
            };

            if (showTimeLog)
            {
                rtbReceivedData.AppendText($"[{message.Timestamp:HH:mm:ss.fff}] ");
            }

            rtbReceivedData.AppendText(displayText);

            if (!displayText.EndsWith('\n') && !displayText.EndsWith('\r'))
            {
                rtbReceivedData.AppendText(Environment.NewLine);
            }
        }

        rtbReceivedData.SelectionStart = rtbReceivedData.TextLength;
        rtbReceivedData.ScrollToCaret();
    }

    public void SetShowTimeStamp(bool show)
    {
        chkShowTimeStamp.Checked = show;
    }

    public bool GetShowTimeStamp()
    {
        return chkShowTimeStamp.Checked;
    }


    //  ----------------------------------------------------------------------------------------
    public void SetLogFilePath(string path)
    {
        lblFilename.Text = string.IsNullOrWhiteSpace(path)
            ? string.Empty
            : $@"...\ComLog\{Path.GetFileName(path)}";
    }

    public void SetStartLog(bool enabled)
    {
        chkEnableLog.CheckedChanged -= ChkEnableLog_CheckedChanged;
        chkEnableLog.Checked = enabled;
        chkEnableLog.CheckedChanged += ChkEnableLog_CheckedChanged;
    }

    public bool GetStartLog()
    {
        return chkEnableLog.Checked;
    }


    //  ----------------------------------------------------------------------------------------
}


