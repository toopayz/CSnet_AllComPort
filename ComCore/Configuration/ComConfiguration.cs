using ComCore.Models;

namespace ComCore.Configuration;

public class ComConfiguration
{
    public bool ShowTimeLog { get; set; } = true;
    public List<ComConnectionConfiguration> Connections { get; set; } = [];
}
