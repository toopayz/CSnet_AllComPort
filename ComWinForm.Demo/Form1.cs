using ComCore.Interfaces;
using ComWinForm.Services;

namespace ComWinForm.Demo;

public partial class Form1 : Form
{
    private readonly IComConfigurationManager _configurationManager;
    private ComConnectionController? _connectionController;

    public Form1(IComConfigurationManager configurationManager)
    {
        InitializeComponent();
        _configurationManager = configurationManager;
        Load += Form1_Load;
        FormClosed += Form1_FormClosed;
    }

    private void Form1_Load(object? sender, EventArgs e)
    {
        _connectionController = new ComConnectionController(_configurationManager);
    }

    private void Form1_FormClosed(object? sender, FormClosedEventArgs e)
    {
        _connectionController?.Dispose();
    }
}