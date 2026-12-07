using CoreCOM.Models;

namespace CoreCOM.Configuration;

public class ComConfiguration
{
    public ComPortSettings ComPort { get; set; } = new();
    public List<string> Commands { get; set; } = [];
}
