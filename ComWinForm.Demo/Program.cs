using ComCore.Services;

namespace ComWinForm.Demo;

internal static class Program
{
    [STAThread]
    static async Task Main()
    {
        ApplicationConfiguration.Initialize();

        await using ComConnectionManager connectionManager = new();

        ComConfigurationManager configurationManager = new(connectionManager);

        Application.Run(new ComMainForm(configurationManager));
    }
}