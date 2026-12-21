using CoreCOM.Enums;
using CoreCOM.Models;

namespace CoreCOM.WinForm.Controls;

public partial class ComPortSettingsView : UserControl
{
    //  ----------------------------------------------------------------------------------------
    private readonly ComPortSimpleView _simpleView;
    private readonly ComPortDetailedView _detailedView;
    private const int SimpleViewHeight = 180;
    private const int DetailedViewHeight = 350;


    //  ----------------------------------------------------------------------------------------
    public event EventHandler? ConnectRequested;
    public event EventHandler? DisconnectRequested;
    public event EventHandler? ApplySettingsRequested;


    //  ----------------------------------------------------------------------------------------
    public ComPortSettingsView()
    {
        InitializeComponent();

        _simpleView = new ComPortSimpleView
        {
            Dock = DockStyle.Fill
        };

        _detailedView = new ComPortDetailedView
        {
            Dock = DockStyle.Fill
        };

        pnlSettingsHost.Controls.Add(_simpleView);
        pnlSettingsHost.Controls.Add(_detailedView);

        _simpleView.ConnectRequested += (_, _) => ConnectRequested?.Invoke(this, EventArgs.Empty);

        _simpleView.DisconnectRequested += (_, _) => DisconnectRequested?.Invoke(this, EventArgs.Empty);

        chkSimpleView.CheckedChanged += (_, _) => UpdateVisibleView();

        btnApplySettings.Click += (_, _) => ApplySettingsRequested?.Invoke(this, EventArgs.Empty);

        UpdateVisibleView();
    }

    public void BindSettings(ComPortSettings settings)
    {
        ArgumentNullException.ThrowIfNull(settings);
        _simpleView.BindSettings(settings);
        _detailedView.BindSettings(settings);
    }

    private void UpdateVisibleView()
    {
        bool isSimpleView = chkSimpleView.Checked;

        _simpleView.Visible = isSimpleView;
        _detailedView.Visible = !isSimpleView;

        Height = isSimpleView
            ? SimpleViewHeight
            : DetailedViewHeight;
    }

    public void SetConnectionState(ComConnectionState state)
    {
        _simpleView.SetConnectionState(state);
        _detailedView.SetConnectionState(state);
    }

}
