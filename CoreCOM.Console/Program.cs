
using CoreCOM.Services;
using CoreCOM.Configuration;

string configPath = Path.Combine(AppContext.BaseDirectory, "Config", "com.json");

var loader = new ComConfigurationLoader();

ComConfiguration? config;

try
{
    Console.WriteLine($"Configuration location: {configPath}");
    config = loader.Load(configPath);
}
catch (Exception ex)
{
    Console.WriteLine($"Configuration loading failed: {ex}");
    return;
}

if (config is null)
{
    Console.WriteLine("Configuration is empty.");
    return;
}

List<string> errors = ComConfigurationValidator.Validate(config);

if (errors.Count > 0)
{
    Console.WriteLine("Configuration validation failed:");

    foreach (string error in errors)
        Console.WriteLine($"- {error}");

    return;
}

//  configuration loaded and validated successfully
Console.WriteLine("Configuration loaded successfully.");
Console.WriteLine();

Console.WriteLine($"Port Name : {config.ComPort.PortName}");
Console.WriteLine($"Baud Rate : {config.ComPort.BaudRate}");
Console.WriteLine($"Data Bits : {config.ComPort.DataBits}");
Console.WriteLine($"Terminator: {config.ComPort.Terminator}");
Console.WriteLine($"Mode      : {config.ComPort.CommunicationMode}");

Console.WriteLine();
Console.WriteLine("Available Commands:");

foreach (string command in config.Commands)
    Console.WriteLine($"- {command}");

Console.WriteLine();
Console.WriteLine("Configuration test PASS.");

//  create COM service instance
await using var comService = new ComPortService("COM3-Test", config.ComPort);

//  event subscribe to connection events
comService.StateChanged += (_, e) =>
{
    Console.WriteLine($"Connection state: {e.PreviousState} -> {e.CurrentState}");
};

comService.DataReceived += (_, e) =>
{
    string hex = Convert.ToHexString(e.Data);
    string text = System.Text.Encoding.UTF8.GetString(e.Data);

    Console.WriteLine(
        $"Received: Length={e.Data.Length}, HEX={hex}, TEXT=[{text}]");
};

comService.ErrorOccurred += (_, e) =>
{
    Console.WriteLine($"COM error: {e.Exception.Message}");
};

//  open and close COM port
try
{
    await comService.OpenAsync();
    Console.WriteLine($"Connection opened successfully. State: {comService.State}");
}
catch (Exception ex)
{
    Console.WriteLine($"Failed to open COM3: {ex.Message}");
}

//  send a command to the COM port
try
{
    await comService.SendTextAsync("STATUS?");
    Console.WriteLine("Command sent: STATUS?");
}
catch (Exception ex)
{
    Console.WriteLine($"Failed to send command: {ex.Message}");
}

//  Wait before closing the connection to allow time for receiving data
await Task.Delay(2000);

//  another test
for (int i = 0; i < 3; i++)
{
    await comService.SendTextAsync($"TEST-{i + 1}");
    await Task.Delay(200);
}

//  close the connection
try
{
    await comService.CloseAsync();
    Console.WriteLine($"Connection closed successfully. State: {comService.State}");
}
catch (Exception ex)
{
    Console.WriteLine($"Failed to close COM3: {ex.Message}");
}


//Console.ReadKey();
