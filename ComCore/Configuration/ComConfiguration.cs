using ComCore.Models;

namespace ComCore.Configuration;

public class ComConfiguration
{
    public List<ComConnectionConfiguration> Connections { get; set; } = [];
}
