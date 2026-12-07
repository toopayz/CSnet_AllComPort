
using System.IO.Ports;
using CoreCOM.Enums;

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

        var settings = configuration.ComPort;

        // Port name
        if (string.IsNullOrWhiteSpace(settings.PortName))
            errors.Add("PortName cannot be empty.");

        // Baud rate
        if (settings.BaudRate <= 0)
            errors.Add("BaudRate must be greater than zero.");

        // Data bits
        if (settings.DataBits < 5 || settings.DataBits > 8)
            errors.Add("DataBits must be between 5 and 8.");

        // Serial port enums
        if (!Enum.IsDefined(settings.Parity))
            errors.Add("Invalid Parity.");

        if (!Enum.IsDefined(settings.StopBits) ||
            settings.StopBits == StopBits.None)
            errors.Add("Invalid StopBits.");

        if (!Enum.IsDefined(settings.Handshake))
            errors.Add("Invalid Handshake.");

        // Timeouts: -1 means infinite
        if (settings.ReadTimeout == 0 || settings.ReadTimeout < -1)
            errors.Add("Invalid ReadTimeout.");

        if (settings.WriteTimeout == 0 || settings.WriteTimeout < -1)
            errors.Add("Invalid WriteTimeout.");

        // Communication settings
        if (!Enum.IsDefined(settings.Terminator))
            errors.Add("Invalid Terminator.");

        if (!Enum.IsDefined(settings.CommunicationMode))
            errors.Add("Invalid CommunicationMode.");

        // Commands
        if (configuration.Commands is null)
            errors.Add("Commands list cannot be null.");

        else if (configuration.Commands.Any(string.IsNullOrWhiteSpace))
            errors.Add("Commands cannot contain empty strings.");

        return errors;
    }
}
