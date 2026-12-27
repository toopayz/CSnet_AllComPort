using ComCore.Services;

namespace ComWinForm.Apps;

internal static class Program
{
    [STAThread]
    static async Task Main()
    {
        ApplicationConfiguration.Initialize();

        ComConnectionManager connectionManager = new();
        ComConfigurationManager configurationManager = new(connectionManager);

        string configurationFile = Path.Combine(AppContext.BaseDirectory, "Configurations", "ComConfig.json");

        try
        {
            using ComWinForm.ComMainForm mainForm =
                new(configurationManager, configurationFile);

            Application.Run(mainForm);
        }
        finally
        {
            await connectionManager.DisposeAsync();
        }
    }
}
