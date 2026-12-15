using System.IO.Ports;
using CoreCOM.Enums;
using CoreCOM.Models;

namespace CoreCOM.Configuration;

public class ComConnectionConfiguration
{
    public string ConnectionId { get; set; } = string.Empty;
    public ComPortSettings ComPort { get; set; } = new();
    public List<string> Commands { get; set; } = [];
}