using System.IO.Ports;
using System.Text;
using CoreCOM.Models;

namespace CoreCOM.Configuration;

public class ComConfigurationValidator
{
    public static List<string> Validate(ComConfiguration configuration)
    {
        ArgumentNullException.ThrowIfNull(configuration);

        List<string> errors = [];

        if (configuration.ComPort is null)
        {
            errors.Add("COM port configuration is missing.");
            return errors;
        }

        errors.AddRange(ValidateSettings(configuration.ComPort));

        // Commands
        if (configuration.Commands is null)
            errors.Add("Commands list cannot be null.");

        else if (configuration.Commands.Any(string.IsNullOrWhiteSpace))
            errors.Add("Commands cannot contain empty strings.");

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

        if (!Enum.IsDefined(settings.Terminator))
            errors.Add("Invalid Terminator.");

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
        }

        return errors;
    }

}
