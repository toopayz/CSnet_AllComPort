namespace CoreCOM.WinForm.Controls;

public partial class ComPortSettingsView : UserControl
{
    private readonly ComPortSimpleView _simpleView;
    private readonly ComPortDetailedView _detailedView;
    private const int SimpleViewHeight = 180;
    private const int DetailedViewHeight = 350;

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

        chkSimpleView.CheckedChanged += (_, _) => UpdateVisibleView();

        UpdateVisibleView();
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
}
