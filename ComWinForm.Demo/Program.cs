using ComCore.Services;
using ComWinForm.Demo.Constant;

namespace ComWinForm.Demo;

internal static class Program
{
    [STAThread]
    static async Task Main()
    {
        ApplicationConfiguration.Initialize();
        await using ComConnectionManager connectionManager = new();
        ComConfigurationManager configurationManager = new(connectionManager);

        string configPath = Path.Combine(
            AppContext.BaseDirectory,
            ConstValue.ConfigPathName,
            ConstValue.ConfigFileName);

        await configurationManager.LoadAsync(configPath);

        Application.Run(new Form1(configurationManager));
    }
}