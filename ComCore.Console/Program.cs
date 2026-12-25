using System.Text;
using ComCore.Enums;
using ComCore.Models;
using ComCore.Services;

namespace ComCore.Console;

internal static class Program
{
    //  ------------------------------------------------------------------------------------------------
    private static async Task Main()
    {
        System.Console.OutputEncoding = Encoding.UTF8;
        bool reset;
        do
        {
            reset = await RunSessionAsync();

        } while (reset);

        System.Console.WriteLine("Console application closed.");
    }


    //  ------------------------------------------------------------------------------------------------
    private static async Task<bool> RunSessionAsync()
    {
        System.Console.Clear();

        System.Console.WriteLine("====================================");
        System.Console.WriteLine("       ComCore Receive Tester");
        System.Console.WriteLine("====================================");
        System.Console.WriteLine();

        System.Console.Write("COM Port (e.g. COM3): ");
        string? portName = System.Console.ReadLine()?.Trim();

        if (string.IsNullOrWhiteSpace(portName))
            return false;

        System.Console.WriteLine();
        System.Console.WriteLine("Select Receive Terminator:");
        System.Console.WriteLine("1. None");
        System.Console.WriteLine("2. CR");
        System.Console.WriteLine("3. LF");
        System.Console.WriteLine("4. CRLF");
        System.Console.Write("Selection: ");

        ComTerminator terminator = System.Console.ReadLine()?.Trim() switch
        {
            "1" => ComTerminator.None,
            "2" => ComTerminator.CR,
            "3" => ComTerminator.LF,
            "4" => ComTerminator.CRLF,
            _ => ComTerminator.CRLF
        };

        System.Console.WriteLine();
        System.Console.Write("Receive Idle Timeout (ms) [300]: ");

        string? timeoutInput = System.Console.ReadLine()?.Trim();
        int idleTimeout = 300;

        if (!string.IsNullOrWhiteSpace(timeoutInput) &&
            (!int.TryParse(timeoutInput, out idleTimeout) ||
             idleTimeout <= 0))
        {
            System.Console.WriteLine("Invalid timeout.");
            return false;
        }

        ComPortSettings settings = new()
        {
            PortName = portName,
            BaudRate = 9600,
            DataBits = 8,
            Parity = System.IO.Ports.Parity.None,
            StopBits = System.IO.Ports.StopBits.One,
            Handshake = System.IO.Ports.Handshake.None,
            Terminator = terminator,
            ReceiveTerminator = terminator,
            ReceiveIdleTimeout = idleTimeout,
            MaxReceiveMessageSize = 65536,
            CommunicationMode = CommunicationMode.Text,
            EncodingName = "UTF-8"
        };

        await using ComPortService connection = new("ConsoleTest", settings);

        connection.DataReceived += Connection_DataReceived;
        connection.MessageReceived += Connection_MessageReceived;
        connection.ErrorOccurred += Connection_ErrorOccurred;

        try
        {
            System.Console.WriteLine();
            System.Console.WriteLine("Opening COM port...");

            await connection.OpenAsync();

            PrintConnectionInfo(portName, terminator, idleTimeout);

            while (true)
            {
                string? input = System.Console.ReadLine();

                if (input is null)
                    return false;

                input = input.Trim();

                if (input.Equals("CLEAR", StringComparison.OrdinalIgnoreCase))
                {
                    System.Console.Clear();
                    PrintConnectionInfo(portName, terminator, idleTimeout);
                    continue;
                }

                if (input.Equals("RESET", StringComparison.OrdinalIgnoreCase))
                {
                    System.Console.WriteLine();
                    System.Console.WriteLine("Resetting COM connection...");
                    return true;
                }

                if (input.Equals("EXIT", StringComparison.OrdinalIgnoreCase))
                {
                    System.Console.WriteLine();
                    System.Console.WriteLine("Closing COM connection...");
                    return false;
                }

                if (string.IsNullOrWhiteSpace(input))
                    continue;

                await connection.SendTextAsync(input);
            }
        }
        catch (Exception ex)
        {
            System.Console.WriteLine();
            System.Console.WriteLine($"ERROR: {ex.Message}");
            System.Console.WriteLine("Press ENTER to exit.");

            System.Console.ReadLine();
            return false;
        }
    }

    private static void PrintConnectionInfo(string portName, ComTerminator terminator, int idleTimeout)
    {
        System.Console.WriteLine();
        System.Console.WriteLine("====================================");
        System.Console.WriteLine("       CONNECTION OPEN");
        System.Console.WriteLine("====================================");
        System.Console.WriteLine($"Port       : {portName}");
        System.Console.WriteLine($"Terminator : {terminator}");
        System.Console.WriteLine($"Idle Time  : {idleTimeout} ms");
        System.Console.WriteLine();
        System.Console.WriteLine("Waiting for incoming data...");
        System.Console.WriteLine("Type text and press ENTER to send.");
        System.Console.WriteLine();
        System.Console.WriteLine("Commands:");
        System.Console.WriteLine("  CLEAR - Clear console display");
        System.Console.WriteLine("  RESET - Restart connection setup");
        System.Console.WriteLine("  EXIT  - Close application");
        System.Console.WriteLine("------------------------------------");
    }

    private static void Connection_DataReceived(object? sender, ComDataReceivedEventArgs e)
    {
        string text = Encoding.UTF8.GetString(e.Data);

        lock (System.Console.Out)
        {
            //  uncomment to enable RAW data
            //System.Console.WriteLine($"[RAW      {DateTime.Now:HH:mm:ss.fff}] {Format(text)}");
        }
    }

    private static void Connection_MessageReceived(object? sender, ComMessageReceivedEventArgs e)
    {
        string text = Encoding.UTF8.GetString(e.Data);
        lock (System.Console.Out)
        {
            System.Console.WriteLine($"[MESSAGE  {e.Timestamp:HH:mm:ss.fff}] {Format(text)}");
        }
    }

    private static void Connection_ErrorOccurred(object? sender, ComErrorEventArgs e)
    {
        lock (System.Console.Out)
        {
            System.Console.WriteLine($"[ERROR    {DateTime.Now:HH:mm:ss.fff}] {e.Exception.Message}");
        }
    }

    private static string Format(string text)
    {
        return text
            .Replace("\r", "<CR>")
            .Replace("\n", "<LF>");
    }
}
