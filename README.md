<p align="center">
  <img src="docs/Images/banner.webp" alt="CSnet_AllComPort Banner" width="100%">
</p>

# TooPayZ AllComPort [2026-12-28_v1.0.10]

A reusable .NET library for serial port communication, connection management, and configurable message handling.

**TooPayZ ComCore** provides a structured API for managing multiple serial port connections, configuring communication settings, transmitting data, and receiving raw data or terminated messages.

The repository also includes **TooPayZ ComWinForm**, a Windows Forms interface built on top of ComCore.

## Repository

[TooPayZ/CSnet_AllComPort](https://github.com/TooPayZ/CSnet_AllComPort)

## Projects

| Project | Description |
|---|---|
| ComCore | Core serial communication library |
| ComWinForm | Windows Forms interface for ComCore |
| ComWinForm.Demo | Demo application demonstrating ComWinForm |

## Features

### ComCore

- Multiple serial port connection management.
- Independent connection identification.
- Asynchronous connection lifecycle management.
- Configurable baud rate, data bits, parity, and stop bits.
- Text, ASCII, and HEX communication modes.
- Configurable text encoding.
- Independent transmit and receive terminators.
- Raw data and message-based receive events.
- Receive idle timeout.
- Maximum receive message size protection.
- Configuration loading, validation, and persistence.
- Connection creation, removal, and replacement.

### ComWinForm

- Visual connection management.
- Simple and detailed serial port settings.
- Data sending and receiving interfaces.
- Integration with ComCore connection management.
- Persistent configuration support.
- Multiple COM connection support in the Windows Forms applications.
- Configurable receive terminators and idle timeout.
- External TXT logging for received messages.
- Independent logging controls for each connection.
- Timestamped log entries.

## Features

### ComCore Console Demo

![ComCore Console Demo](docs/Images/console.png)

### ComWinForm Demo

![ComWinForm Demo](docs/Images/winform.png)

## Requirements

- .NET 10 SDK
- Windows for ComWinForm
- A supported serial port device or virtual COM port for communication testing.

## Package Distribution

All TooPayZ packages are distributed through [NuGet.org](https://www.nuget.org/).

| Package | Package source |
|---|---|
| TooPayZ.JsonCore | NuGet.org |
| TooPayZ.ComCore | NuGet.org |
| TooPayZ.ComWinForm | NuGet.org |

`TooPayZ.ComCore` and `TooPayZ.ComWinForm` depend on `TooPayZ.JsonCore`, which NuGet retrieves automatically as a package dependency.

## Installation

### ComCore

```bash
dotnet add package TooPayZ.ComCore
```

### ComWinForm

```bash
dotnet add package TooPayZ.ComWinForm
```

ComWinForm includes `ComCore.dll` in its NuGet package. You do not need to install `TooPayZ.ComCore` separately when using ComWinForm.

### JsonCore

```bash
dotnet add package TooPayZ.JsonCore
```
## Getting Started with ComCore

### Create a connection

```csharp
using ComCore.Interfaces;
using ComCore.Models;
using ComCore.Services;

await using IComConnectionManager manager =
    new ComConnectionManager();

ComPortSettings settings = new()
{
    PortName = "COM3",
    BaudRate = 9600,
    DataBits = 8
};

IComPortService connection =
    manager.CreateConnection("Device1", settings);
```

### Subscribe to communication events

```csharp
connection.DataReceived += (sender, e) =>
{
    // Handle incoming raw data.
};

connection.MessageReceived += (sender, e) =>
{
    // Handle a complete received message.
};

connection.StateChanged += (sender, e) =>
{
    // Handle connection state changes.
};

connection.ErrorOccurred += (sender, e) =>
{
    // Handle communication errors.
};
```

### Open the connection and send data

```csharp
await connection.OpenAsync();

await connection.SendTextAsync("HELLO");
```

To send binary data:

```csharp
byte[] data = [0x01, 0x02, 0x03];

await connection.SendAsync(data);
```

### Close the connection

```csharp
await connection.CloseAsync();
```

The connection manager implements `IAsyncDisposable`. Disposing it releases its managed connections.

## Serial Port Settings

`ComPortSettings` provides configurable serial communication parameters.

| Property | Default | Description |
|---|---|---|
| PortName | COM1 | Serial port name |
| BaudRate | 9600 | Communication speed |
| DataBits | 8 | Number of data bits |
| Parity | None | Parity configuration |
| StopBits | One | Stop bit configuration |
| Handshake | None | Flow control |
| ReadTimeout | 1000 | Read timeout |
| WriteTimeout | 1000 | Write timeout |
| ReceiveIdleTimeout | 300 | Receive idle timeout |
| MaxReceiveMessageSize | 65536 | Maximum receive message size |
| Terminator | CRLF | Transmit terminator |
| ReceiveTerminator | CRLF | Receive message terminator |
| CommunicationMode | Text | Text or binary communication |
| EncodingName | UTF-8 | Text encoding |

Example:

```csharp
using ComCore.Enums;
using ComCore.Models;

ComPortSettings settings = new()
{
    PortName = "COM4",
    BaudRate = 115200,
    DataBits = 8,
    Parity = System.IO.Ports.Parity.None,
    StopBits = System.IO.Ports.StopBits.One,
    Handshake = System.IO.Ports.Handshake.None,
    Terminator = ComTerminator.CRLF,
    ReceiveTerminator = ComTerminator.CRLF,
    CommunicationMode = CommunicationMode.Text,
    EncodingName = "UTF-8"
};
```

### Receive Terminator Configuration

`ReceiveTerminator` determines how incoming serial data is divided into complete messages.

Supported values:

| ReceiveTerminator | Description |
|---|---|
| `None` | Uses the receive idle timeout to determine message boundaries. |
| `CR` | Uses Carriage Return (`\r`, `0x0D`) as the message terminator. |
| `LF` | Uses Line Feed (`\n`, `0x0A`) as the message terminator. |
| `CRLF` | Uses Carriage Return followed by Line Feed (`\r\n`, `0x0D 0x0A`) as the message terminator. |

**Important notes:**

- The configured terminator is matched against incoming bytes.
- `CR` and `LF` can also match the corresponding characters within a `CRLF` sequence.
- When using `CR` with incoming `CRLF`, the remaining `LF` byte is retained in the receive buffer and may appear at the beginning of the next message.
- When using `LF` with incoming `CRLF`, the preceding `CR` byte remains part of the extracted message.
- A terminator can be received across multiple serial data events; the receive buffer retains incomplete data until the complete terminator is received.
- When using `None`, message boundaries are determined by `ReceiveIdleTimeout`.

**Recommendation:** Configure `ReceiveTerminator` to match the line-ending convention used by the connected device whenever possible.

#### Receive Terminator Compatibility

The following table shows the results of testing different combinations of transmit (`Terminator`) and receive (`ReceiveTerminator`) settings.

| Send / Recv | NONE | CR | LF | CRLF |
|:---|:---:|:---:|:---:|:---:|
| **CR** | 🟢 YES | 🟢 YES | 🔴 NO | 🔴 NO |
| **LF** | 🟢 YES | 🔴 NO | 🟢 YES | 🔴 NO |
| **CRLF** | 🟢 YES | 🟢 YES | 🟢 YES | 🟢 YES |
| **NONE** | 🟢 YES | 🔴 NO | 🔴 NO | 🔴 NO |

**Notes:**
- `YES` means a complete message was successfully received.
- `NO` means the configured receive terminator was not detected, so no complete message event was raised.
- `NONE` uses the receive idle-timeout mechanism instead of a terminator.
- Results are based on testing with the current ComCore implementation.

## Connection Management

`IComConnectionManager` provides the following operations:

| Method | Description |
|---|---|
| CreateConnection | Creates and registers a connection |
| GetConnection | Retrieves a connection by ID |
| RemoveConnectionAsync | Removes and disposes a connection |
| ReplaceConnectionAsync | Replaces a connection with updated settings |

Connections are identified by their connection IDs, allowing multiple devices to be managed independently.

## Configuration Management

`ComConfigurationManager` provides configuration loading, validation, and persistence.

It supports:

- Loading configuration from a JSON file.
- Creating runtime connections from loaded configuration.
- Adding and removing connections.
- Updating connection settings.
- Persisting configuration changes.
- Replacing runtime connections when communication settings change.

Example:

```csharp
using ComCore.Interfaces;
using ComCore.Services;

await using IComConnectionManager connectionManager =
    new ComConnectionManager();

IComConfigurationManager configurationManager =
    new ComConfigurationManager(connectionManager);

await configurationManager.LoadAsync("comconfig.json");
```

After loading, connections can be accessed through:

```csharp
IComPortService? connection =
    configurationManager.GetConnection("Device1");
```

Configuration changes can be persisted using `SaveAsync`, `AddConnectionAsync`, `UpdateConnectionAsync`, and `RemoveConnectionAsync`.

## ComWinForm

ComWinForm provides a Windows Forms user interface built on ComCore.

It includes:

- Connection list management.
- Adding and removing connections.
- Simple and detailed COM port settings.
- Data transmission interface.
- Data reception interface.
- Connection state and error handling.

The WinForms package is intended for Windows desktop applications targeting .NET 10.

See the `ComWinForm.Demo` project for an example application.

## Architecture

```text
Application
    |
    +-- ComWinForm (Optional UI)
    |       |
    |       +-- ComCore
    |
    +-- ComCore (Direct API)
            |
            +-- Configuration
            +-- Connection Management
            +-- Serial Port Services
            +-- Communication Events
```

ComCore is independent of Windows Forms and can be used directly by other .NET application types.

## Scope

ComCore provides serial communication infrastructure for devices using interfaces such as RS232, RS485, RS422, and UART.

The library focuses on serial communication, connection management, and message handling. It does not itself provide a Modbus protocol implementation.

## License

This project is licensed under the MIT License. See [LICENSE](LICENSE) for details.

Copyright (c) 2026 TooPayZ