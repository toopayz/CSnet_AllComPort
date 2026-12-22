using System.IO.Ports;
using CoreCOM.Enums;
using CoreCOM.Models;

namespace CoreCOM.WinForm.Controls;

public partial class ComPortDetailedView : UserControl
{
    //  ----------------------------------------------------------------------------------------
    private bool _isBinding;


    //  ----------------------------------------------------------------------------------------
    public ComPortSettings? Settings { get; private set; }


    //  ----------------------------------------------------------------------------------------
    public ComPortDetailedView()
    {
        InitializeComponent();

        cboDataBits.Items.AddRange([5, 6, 7, 8]);

        cboParity.Items.AddRange(Enum.GetValues<Parity>().Cast<object>().ToArray());
        cboStopBits.Items.AddRange(Enum.GetValues<StopBits>().Cast<object>().ToArray());
        cboHandshake.Items.AddRange(Enum.GetValues<Handshake>().Cast<object>().ToArray());
        cboCommunicationMode.Items.AddRange(Enum.GetValues<CommunicationMode>().Cast<object>().ToArray());
        cboTerminator.Items.AddRange(Enum.GetValues<ComTerminator>().Cast<object>().ToArray());
        cboReceiveTerminator.Items.AddRange(Enum.GetValues<ComTerminator>().Cast<object>().ToArray());

        cboEncoding.Items.AddRange(
            System.Text.Encoding.GetEncodings()
                .Select(x => x.Name)
                .Distinct(StringComparer.OrdinalIgnoreCase)
                .Order()
                .ToArray());

        cboDataBits.SelectedIndexChanged += (_, _) =>
        {
            if (!_isBinding && Settings is not null &&
                cboDataBits.SelectedItem is int value)
                Settings.DataBits = value;
        };

        cboParity.SelectedIndexChanged += (_, _) =>
        {
            if (!_isBinding && Settings is not null &&
                cboParity.SelectedItem is Parity value)
                Settings.Parity = value;
        };

        cboStopBits.SelectedIndexChanged += (_, _) =>
        {
            if (!_isBinding && Settings is not null &&
                cboStopBits.SelectedItem is StopBits value)
                Settings.StopBits = value;
        };

        cboHandshake.SelectedIndexChanged += (_, _) =>
        {
            if (!_isBinding && Settings is not null &&
                cboHandshake.SelectedItem is Handshake value)
                Settings.Handshake = value;
        };

        cboCommunicationMode.SelectedIndexChanged += (_, _) =>
        {
            if (!_isBinding && Settings is not null &&
                cboCommunicationMode.SelectedItem is CommunicationMode value)
                Settings.CommunicationMode = value;
        };

        cboEncoding.SelectedIndexChanged += (_, _) =>
        {
            if (!_isBinding && Settings is not null &&
                cboEncoding.SelectedItem is string value)
                Settings.EncodingName = value;
        };

        cboTerminator.SelectedIndexChanged += (_, _) =>
        {
            if (!_isBinding && Settings is not null &&
                cboTerminator.SelectedItem is ComTerminator value)
                Settings.Terminator = value;
        };

        cboReceiveTerminator.SelectedIndexChanged += (_, _) =>
        {
            if (!_isBinding && Settings is not null &&
                cboReceiveTerminator.SelectedItem is ComTerminator value)
                Settings.ReceiveTerminator = value;
        };

        nudReadTimeout.ValueChanged += (_, _) =>
        {
            if (!_isBinding && Settings is not null)
                Settings.ReadTimeout = decimal.ToInt32(nudReadTimeout.Value);
        };

        nudWriteTimeout.ValueChanged += (_, _) =>
        {
            if (!_isBinding && Settings is not null)
                Settings.WriteTimeout = decimal.ToInt32(nudWriteTimeout.Value);
        };

        nudMaxReceiveMessageSize.ValueChanged += (_, _) =>
        {
            if (!_isBinding && Settings is not null)
                Settings.MaxReceiveMessageSize =
                    decimal.ToInt32(nudMaxReceiveMessageSize.Value);
        };
    }

    public void BindSettings(ComPortSettings settings)
    {
        ArgumentNullException.ThrowIfNull(settings);

        _isBinding = true;

        try
        {
            Settings = settings;
            cboDataBits.SelectedItem = settings.DataBits;
            cboParity.SelectedItem = settings.Parity;
            cboStopBits.SelectedItem = settings.StopBits;
            cboHandshake.SelectedItem = settings.Handshake;
            cboCommunicationMode.SelectedItem = settings.CommunicationMode;
            cboEncoding.SelectedItem = settings.EncodingName;

            if (cboEncoding.SelectedIndex < 0)
            {
                cboEncoding.Items.Add(settings.EncodingName);
                cboEncoding.SelectedItem = settings.EncodingName;
            }

            cboTerminator.SelectedItem = settings.Terminator;
            cboReceiveTerminator.SelectedItem = settings.ReceiveTerminator;

            nudReadTimeout.Value = Math.Clamp(
                settings.ReadTimeout,
                (int)nudReadTimeout.Minimum,
                (int)nudReadTimeout.Maximum);

            nudWriteTimeout.Value = Math.Clamp(
                settings.WriteTimeout,
                (int)nudWriteTimeout.Minimum,
                (int)nudWriteTimeout.Maximum);

            nudMaxReceiveMessageSize.Value = Math.Clamp(
                settings.MaxReceiveMessageSize,
                (int)nudMaxReceiveMessageSize.Minimum,
                (int)nudMaxReceiveMessageSize.Maximum);
        }
        finally
        {
            _isBinding = false;
        }
    }

    public void SetConnectionState(ComConnectionState state)
    {
        Enabled = state is ComConnectionState.Closed
                        or ComConnectionState.Faulted;
    }

}
