using System.Collections.ObjectModel;
using System.Collections.Specialized;
using CoreCOM.WinForm.Models;

namespace CoreCOM.WinForm.Controls;

public partial class ConnectionListView : UserControl
{
    //  ----------------------------------------------------------------------------------------
    private ObservableCollection<ConnectionViewModel>? _connections;
    private bool _isUpdating;


    //  ----------------------------------------------------------------------------------------
    public event EventHandler<ConnectionViewModel?>? SelectionChanged;
    public event EventHandler? AddConnectionRequested;
    public event EventHandler<ConnectionViewModel?>? RemoveConnectionRequested;
    public ConnectionViewModel? SelectedConnection =>
        lstConnections.SelectedItem as ConnectionViewModel;


    //  ----------------------------------------------------------------------------------------
    private void Connections_CollectionChanged(object? sender, NotifyCollectionChangedEventArgs e)
    {
        RefreshConnections();
    }

    private void RefreshConnections()
    {
        if (_connections is null)
            return;

        ConnectionViewModel? selected = SelectedConnection;

        if (selected is not null && !_connections.Contains(selected))
            selected = null;

        _isUpdating = true;
        lstConnections.BeginUpdate();

        try
        {
            lstConnections.Items.Clear();

            foreach (ConnectionViewModel connection in _connections)
                lstConnections.Items.Add(connection);

            lstConnections.SelectedItem = selected;
        }
        finally
        {
            lstConnections.EndUpdate();
            _isUpdating = false;
        }
    }
    
    private void ConnectionListView_Disposed(object? sender, EventArgs e)
    {
        _connections?.CollectionChanged -= Connections_CollectionChanged;
        _connections = null;
    }

    //  ----------------------------------------------------------------------------------------
    public ConnectionListView()
    {
        InitializeComponent();

        lstConnections.DisplayMember = nameof(ConnectionViewModel.ConnectionId);

        lstConnections.SelectedIndexChanged += (_, _) =>
        {
            btnRemoveConnection.Enabled = SelectedConnection is not null;
            if (!_isUpdating)
                SelectionChanged?.Invoke(this, SelectedConnection);
        };

        btnAddConnection.Click += (_, _) =>
            AddConnectionRequested?.Invoke(this, EventArgs.Empty);

        btnRemoveConnection.Click += (_, _) =>
            RemoveConnectionRequested?.Invoke(this, SelectedConnection);

        btnRemoveConnection.Enabled = false;
    }

    public void SetConnections(ObservableCollection<ConnectionViewModel> connections)
    {
        ArgumentNullException.ThrowIfNull(connections);

        _connections?.CollectionChanged -= Connections_CollectionChanged;
        _connections = connections;
        _connections.CollectionChanged += Connections_CollectionChanged;

        RefreshConnections();
    }

    public void SelectConnection(ConnectionViewModel? connection)
    {
        if (connection is not null &&
            (_connections is null || !_connections.Contains(connection)))
        {
            throw new ArgumentException("The connection does not belong to this connection list.",
                nameof(connection));
        }

        lstConnections.SelectedItem = connection;
    }

    public void SetRemoveEnabled(bool enabled)
    {
        btnRemoveConnection.Enabled = enabled;
    }


}
