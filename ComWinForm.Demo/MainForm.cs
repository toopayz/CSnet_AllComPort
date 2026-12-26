
using ComCore.Services;
using ComWinForm.Demo.Constant;
using ComWinForm.Models;

namespace ComWinForm.Demo;

public partial class MainForm : Form
{
    //  ------------------------------------------------------------------------------------------------
    private bool _isShuttingDown;
    private ComMainForm? _comMainForm;
    private readonly ComConnectionManager _connectionManager;
    private readonly ComConfigurationManager _configurationManager;
    private readonly Dictionary<string, RichTextBox> _connectionDisplays;

    //  ------------------------------------------------------------------------------------------------
    public MainForm()
    {
        InitializeComponent();

        _connectionManager = new ComConnectionManager();
        _configurationManager = new ComConfigurationManager(_connectionManager);

        FormClosing += MainForm_FormClosing;

        _connectionDisplays = new Dictionary<string, RichTextBox>(StringComparer.OrdinalIgnoreCase)
        {
            [ConstValue.ComPortId_01] = rtbCom11,
            [ConstValue.ComPortId_02] = rtbCom22,
            [ConstValue.ComPortId_03] = rtbCom33
            // add another device, see ConstValue.cs and JSON file
        };
        labDevice11.Text = ConstValue.ComPortId_01;
        labDevice22.Text = ConstValue.ComPortId_02;
        labDevice33.Text = ConstValue.ComPortId_03;
    }


    //  ------------------------------------------------------------------------------------------------
    private void ComMainForm_FormClosing(object? sender, FormClosingEventArgs e)
    {
        if (!_isShuttingDown && e.CloseReason == CloseReason.UserClosing)
        {
            e.Cancel = true;
            _comMainForm?.Hide();
        }
    }

    private async void MainForm_FormClosing(object? sender, FormClosingEventArgs e)
    {
        if (_isShuttingDown)
            return;

        e.Cancel = true;
        _isShuttingDown = true;

        try
        {
            if (_comMainForm is not null && !_comMainForm.IsDisposed)
            {
                _comMainForm.FormClosing -= ComMainForm_FormClosing;
                _comMainForm.Close();
                _comMainForm.Dispose();
                _comMainForm = null;
            }

            await _connectionManager.DisposeAsync();
        }
        catch (Exception ex)
        {
            MessageBox.Show(
                ex.Message,
                "Shutdown Error",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error);
        }
        finally
        {
            if (!IsDisposed && IsHandleCreated)
                BeginInvoke(Close);
        }
    }

    private void BtnOpenComWinForm_Click(object? sender, EventArgs e)
    {
        try
        {
            string configurationFile = Path.Combine(
                AppContext.BaseDirectory,
                ConstValue.ConfigPathName,
                ConstValue.ConfigFileName);

            if (_comMainForm == null || _comMainForm.IsDisposed)
            {
                _comMainForm = new ComMainForm(_configurationManager, configurationFile);
                _comMainForm.FormClosing += ComMainForm_FormClosing;
                //  unComment to see RAW received data
                //_comMainForm.ConnectionDataReceived += ComMainForm_ConnectionDataReceived;
                _comMainForm.ConnectionMessageReceived += ComMainForm_ConnectionMessageReceived;
            }

            _comMainForm.Show();
            _comMainForm.BringToFront();
        }
        catch (Exception ex)
        {
            MessageBox.Show(
                ex.Message,
                "COM Communication Error",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error);
        }
    }

    private void ComMainForm_ConnectionDataReceived(object? sender, ComConnectionDataReceivedEventArgs e)
    {
        if (!_connectionDisplays.TryGetValue(e.ConnectionId, out RichTextBox? richTextBox))
        {
            return;
        }

        if (richTextBox.InvokeRequired)
        {
            richTextBox.BeginInvoke(() => ComMainForm_ConnectionDataReceived(sender, e));
            return;
        }

        string receivedText = System.Text.Encoding.UTF8.GetString(e.Data)
            .Replace("\r", "\\r")
            .Replace("\n", "\\n");
        richTextBox.AppendText($"[{e.Timestamp:HH:mm:ss.fff}] {receivedText}{Environment.NewLine}");
        richTextBox.ScrollToCaret();
    }

    private void ComMainForm_ConnectionMessageReceived(object? sender, ComConnectionMessageReceivedEventArgs e)
    {
        if (!_connectionDisplays.TryGetValue(e.ConnectionId, out RichTextBox? richTextBox))
            return;

        if (richTextBox.InvokeRequired)
        {
            richTextBox.BeginInvoke(() => ComMainForm_ConnectionMessageReceived(sender, e));
            return;
        }

        string receivedText = System.Text.Encoding.UTF8.GetString(e.Data)
            .TrimEnd('\r', '\n');
        richTextBox.AppendText($"[{e.Timestamp:HH:mm:ss.fff}] {receivedText}{Environment.NewLine}");
        richTextBox.ScrollToCaret();
    }

    //  ------------------------------------------------------------------------------------------------
    private void BtnClear11_Click(object sender, EventArgs e)
    {
             if (sender == btnClear11)      rtbCom11.Clear();
        else if (sender == btnClear22)      rtbCom22.Clear();
        else if (sender == btnClear33)      rtbCom33.Clear();
    }

    //  ------------------------------------------------------------------------------------------------
}
