using CoreCOM.WinForm.Models;

namespace CoreCOM.WinForm.Controls;

public partial class ConnectionListView : UserControl
{
    public event EventHandler<ConnectionViewModel?>? SelectionChanged;
    public event EventHandler? AddConnectionRequested;
    public event EventHandler<ConnectionViewModel?>? RemoveConnectionRequested;
    public ConnectionViewModel? SelectedConnection =>
        lstConnections.SelectedItem as ConnectionViewModel;


    public ConnectionListView()
    {
        InitializeComponent();

        lstConnections.DisplayMember = nameof(ConnectionViewModel.ConnectionId);

        lstConnections.SelectedIndexChanged += (_, _) =>
            SelectionChanged?.Invoke(this, SelectedConnection);

        btnAddConnection.Click += (_, _) =>
            AddConnectionRequested?.Invoke(this, EventArgs.Empty);

        btnRemoveConnection.Click += (_, _) =>
            RemoveConnectionRequested?.Invoke(this, SelectedConnection);
    }

    public void SetConnections(IEnumerable<ConnectionViewModel> connections)
    {
        ArgumentNullException.ThrowIfNull(connections);
        ConnectionViewModel? selected = SelectedConnection;
        lstConnections.BeginUpdate();

        try
        {
            lstConnections.Items.Clear();

            foreach (ConnectionViewModel connection in connections)
                lstConnections.Items.Add(connection);

            if (selected is not null)
                lstConnections.SelectedItem = selected;
        }
        finally
        {
            lstConnections.EndUpdate();
        }
    }

    public void SelectConnection(ConnectionViewModel? connection)
    {
        lstConnections.SelectedItem = connection;
    }

    public void SetRemoveEnabled(bool enabled)
    {
        btnRemoveConnection.Enabled = enabled;
    }
}
