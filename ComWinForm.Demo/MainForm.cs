
using ComCore.Services;
using ComWinForm;
using ComWinForm.Demo.Constant;

namespace ComWinForm.Demo;

public partial class MainForm : Form
{
    //  ------------------------------------------------------------------------------------------------
    private readonly ComConnectionManager _connectionManager;
    private readonly ComConfigurationManager _configurationManager;
    private ComMainForm? _comMainForm;
    private bool _isShuttingDown;


    //  ------------------------------------------------------------------------------------------------
    public MainForm()
    {
        InitializeComponent();

        _connectionManager = new ComConnectionManager();
        _configurationManager = new ComConfigurationManager(_connectionManager);

        FormClosing += MainForm_FormClosing;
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
            BeginInvoke(Close);
        }
    }

    private void btnOpenComWinForm_Click(object? sender, EventArgs e)
    {
        try
        {
            string configurationFile = Path.Combine(
                AppContext.BaseDirectory,
                ConstValue.ConfigPathName,
                ConstValue.ConfigFileName);

            if (_comMainForm == null || _comMainForm.IsDisposed)
            {
                _comMainForm = new ComMainForm(
                    _configurationManager,
                    configurationFile);

                _comMainForm.FormClosing += ComMainForm_FormClosing;
               // _comMainForm.ConnectionDataReceived += ComMainForm_ConnectionDataReceived;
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

    /*
    private void ComMainForm_ConnectionDataReceived(object? sender, ComConnectionDataReceivedEventArgs e)
    {
        if (InvokeRequired)
        {
            BeginInvoke(() =>
                ComMainForm_ConnectionDataReceived(sender, e));
            return;
        }

        richTextBox1.AppendText(
            $"[{e.Timestamp:HH:mm:ss.fff}] " +
            $"[{e.ConnectionId}] " +
            $"{System.Text.Encoding.UTF8.GetString(e.Data)}" +
            Environment.NewLine);
    }//*/

    //  ------------------------------------------------------------------------------------------------
}
