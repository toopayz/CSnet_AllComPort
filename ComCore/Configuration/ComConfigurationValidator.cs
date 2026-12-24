using System.IO.Ports;
using System.Text;
using ComCore.Models;

namespace ComCore.Configuration;

public static class ComConfigurationValidator
{
    public static List<string> Validate(ComConfiguration configuration)
    {
        ArgumentNullException.ThrowIfNull(configuration);

        List<string> errors = [];

        if (configuration.Connections is null)
        {
            errors.Add("Connections list cannot be null.");
            return errors;
        }

        HashSet<string> connectionIds = new(StringComparer.OrdinalIgnoreCase);
        HashSet<string> portNames = new(StringComparer.OrdinalIgnoreCase);

        foreach (ComConnectionConfiguration connection in configuration.Connections)
        {
            //  Validate connection
            if (connection is null)
            {
                errors.Add("Connections cannot contain null entries.");
                continue;
            }

            //  Validate ConnectionId
            if (string.IsNullOrWhiteSpace(connection.ConnectionId))
            {
                errors.Add("ConnectionId cannot be empty.");
            }
            else if (!connectionIds.Add(connection.ConnectionId))
            {
                errors.Add($"Duplicate ConnectionId: {connection.ConnectionId}");
            }

            // Validate ComPortSettings
            if (connection.ComPort is null)
            {
                errors.Add($"COM port settings are missing for '{connection.ConnectionId}'.");
            }
            else
            {
                errors.AddRange(ValidateSettings(connection.ComPort));

                if (!string.IsNullOrWhiteSpace(connection.ComPort.PortName) &&
                    !portNames.Add(connection.ComPort.PortName))
                {
                    errors.Add($"Duplicate PortName: {connection.ComPort.PortName}");
                }
            }

            //  Validate Commands
            if (connection.Commands is null)
            {
                errors.Add($"Commands list cannot be null for '{connection.ConnectionId}'.");
            }
            else if (connection.Commands.Any(string.IsNullOrWhiteSpace))
            {
                errors.Add($"Commands cannot contain empty strings for '{connection.ConnectionId}'.");
            }
        }

        return errors;
    }

    public static List<string> ValidateSettings(ComPortSettings settings)
    {
        ArgumentNullException.ThrowIfNull(settings);

        List<string> errors = [];

        if (string.IsNullOrWhiteSpace(settings.PortName))
            errors.Add("PortName cannot be empty.");

        if (settings.BaudRate <= 0)
            errors.Add("BaudRate must be greater than zero.");

        if (settings.DataBits < 5 || settings.DataBits > 8)
            errors.Add("DataBits must be between 5 and 8.");

        if (!Enum.IsDefined(settings.Parity))
            errors.Add("Invalid Parity.");

        if (!Enum.IsDefined(settings.StopBits) || settings.StopBits == StopBits.None)
            errors.Add("Invalid StopBits.");

        if (!Enum.IsDefined(settings.Handshake))
            errors.Add("Invalid Handshake.");

        if (settings.ReadTimeout == 0 || settings.ReadTimeout < -1)
            errors.Add("Invalid ReadTimeout.");

        if (settings.WriteTimeout == 0 || settings.WriteTimeout < -1)
            errors.Add("Invalid WriteTimeout.");

        if (settings.ReceiveIdleTimeout <= 0)
            errors.Add("ReceiveIdleTimeout must be greater than zero.");

        if (settings.MaxReceiveMessageSize <= 0)
            errors.Add("MaxReceiveMessageSize must be greater than zero.");

        if (!Enum.IsDefined(settings.Terminator))
            errors.Add("Invalid Terminator.");

        if (!Enum.IsDefined(settings.ReceiveTerminator))
            errors.Add("Invalid ReceiveTerminator.");

        if (!Enum.IsDefined(settings.CommunicationMode))
            errors.Add("Invalid CommunicationMode.");

        if (string.IsNullOrWhiteSpace(settings.EncodingName))
        {
            errors.Add("EncodingName cannot be empty.");
        }
        else
        {
            try
            {
                Encoding.GetEncoding(settings.EncodingName);
            }
            catch (ArgumentException)
            {
                errors.Add($"Invalid EncodingName: {settings.EncodingName}");
            }
            catch (NotSupportedException)
            {
                errors.Add($"Unsupported EncodingName: {settings.EncodingName}");
            }
        }

        return errors;
    }

}

