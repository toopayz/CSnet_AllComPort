using System.Text;
using CoreCOM.Configuration;
using CoreCOM.Enums;
using CoreCOM.Interfaces;
using CoreCOM.Services;


//  ----------------------------------------------------------------------------------------
string configPath = Path.Combine(AppContext.BaseDirectory, "Config", "com.json");

//  Load, Config, and Validation
#region
//  Load the COM configuration
ComConfigurationLoader loader = new();
ComConfiguration? config = await loader.LoadAsync(configPath);

if (config is null)
{
    Console.WriteLine("Failed to load COM configuration.");
    return;
}

//  Validate the configuration
List<string> validationErrors = ComConfigurationValidator.Validate(config);

if (validationErrors.Count > 0)
{
    Console.WriteLine("Configuration validation failed:");
    foreach (string error in validationErrors)
    {
        Console.WriteLine($"- {error}");
    }
    return;
}

Console.WriteLine("Configuration validation: PASS");

#endregion

//  ----------------------------------------------------------------------------------------

//  Create the connection manager
await using ComConnectionManager manager = new();

ComConnectionConfiguration itemXX = config.Connections[0];

//  Create connection using JSON settings
IComPortService connection = manager.CreateConnection("Device1", itemXX.ComPort);
Console.WriteLine($"Connection ID: {connection.ConnectionId}");
Console.WriteLine($"Port Name    : {connection.PortName}");
Console.WriteLine($"Initial State: {connection.State}");
Console.WriteLine($"Total connections created: {manager.Connections.Count}");

//  receive message data with CRLF termintator
connection.MessageReceived += (_, e) =>
{
    string message = Encoding.UTF8.GetString(e.Data);
    Console.WriteLine($"[{connection.ConnectionId}] MESSAGE: {message}");
};

connection.StateChanged += (_, e) =>
{
    Console.WriteLine(
        $"[{connection.ConnectionId}] STATE: " +
        $"{e.PreviousState} -> {e.CurrentState}");
};

connection.ErrorOccurred += (_, e) =>
{
    Console.WriteLine($"[{connection.ConnectionId}] ERROR: {e.Exception.Message}");
};

try
{
    await connection.OpenAsync();
    Console.WriteLine($"[{connection.ConnectionId}] Opened successfully.");
}
catch (Exception ex)
{
    Console.WriteLine($"[{connection.ConnectionId}] Failed to open: {ex.Message}");
}

if (connection.State != ComConnectionState.Open)
{
    return;
}

//  ----------------------------------------------------------------------------------------
//  "Terminator": "NONE",
//  "ReceiveTerminator": "CRLF",

// First transmission: no terminator
await connection.SendTextAsync("Hello WORLD");
Console.WriteLine($"[{connection.ConnectionId}] SENT: Hello WORLD");
await Task.Delay(500);
await connection.CloseAsync();

await Task.Delay(2000);

// Reopen connection
await connection.OpenAsync();
await Task.Delay(500);
// Second transmission: explicit CRLF
await connection.SendTextAsync("Hello WORLD CRLF\r\n");
Console.WriteLine($"[{connection.ConnectionId}] SENT: Hello WORLD CRLF");


await Task.Delay(2000);
//  ----------------------------------------------------------------------------------------