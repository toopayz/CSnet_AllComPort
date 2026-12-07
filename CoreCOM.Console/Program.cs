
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

Console.ReadKey();
