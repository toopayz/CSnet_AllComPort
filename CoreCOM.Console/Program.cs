using CoreCOM.Interfaces;
using CoreCOM.Models;
using CoreCOM.Services;

//  ----------------------------------------------------------------------------------------
await using ComConnectionManager manager = new();

ComPortSettings settings3 = new()
{
    PortName = "COM3",
    BaudRate = 9600
};

ComPortSettings settings4 = new()
{
    PortName = "COM4",
    BaudRate = 9600
};

ComPortSettings settings5 = new()
{
    PortName = "COM5",
    BaudRate = 9600
};

//  Create connections for COM3, COM4, and COM5
IComPortService com3 = manager.CreateConnection("Device3", settings3);
IComPortService com4 = manager.CreateConnection("Device4", settings4);
IComPortService com5 = manager.CreateConnection("Device5", settings5);

Console.WriteLine($"Connections created: {manager.Connections.Count}");

//  Subscribe to the DataReceived event for each connection
com3.DataReceived += (_, e) => Console.WriteLine($"[COM3] Received: {Convert.ToHexString(e.Data)}");
com4.DataReceived += (_, e) => Console.WriteLine($"[COM4] Received: {Convert.ToHexString(e.Data)}");
com5.DataReceived += (_, e) => Console.WriteLine($"[COM5] Received: {Convert.ToHexString(e.Data)}");

//  Open the connections
await com3.OpenAsync();
await com4.OpenAsync();
await com5.OpenAsync();

Console.WriteLine("Removing Device4...");
await manager.RemoveConnectionAsync("Device4");

Console.WriteLine($"COM3: {com3.State}");
Console.WriteLine($"COM5: {com5.State}");
//Console.WriteLine($"COM4: {com4.State}");
Console.WriteLine($"Device4 exists: {manager.GetConnection("Device4") is not null}");

//  Send test data to each connection
//await com3.SendTextAsync("TEST-COM3");
await com4.SendTextAsync("TEST-COM4");
//await com5.SendTextAsync("TEST-COM5");

await com3.SendTextAsync("AFTER-REMOVE-COM3");
await com5.SendTextAsync("AFTER-REMOVE-COM5");

await Task.Delay(2000);

Console.WriteLine("Disposing manager...");
await manager.DisposeAsync();
Console.WriteLine($"COM3: {com3.State}");
Console.WriteLine($"COM5: {com5.State}");

Console.WriteLine("Program reached cleanup.");
