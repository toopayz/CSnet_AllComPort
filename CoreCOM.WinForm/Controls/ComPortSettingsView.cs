namespace CoreCOM.WinForm.Controls;

public partial class ComPortSettingsView : UserControl
{
    private readonly ComPortSimpleView _simpleView;
    private readonly ComPortDetailedView _detailedView;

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
        _simpleView.Visible = chkSimpleView.Checked;
        _detailedView.Visible = !chkSimpleView.Checked;
    }
}
