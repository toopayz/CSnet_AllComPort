using ComCore.Services;

namespace ComWinForm.Apps;

internal static class Program
{
    [STAThread]
    static void Main()
    {
        ApplicationConfiguration.Initialize();

        ComConnectionManager connectionManager = new();
        ComConfigurationManager configurationManager = new(connectionManager);

        string configurationFile = Path.Combine(AppContext.BaseDirectory, "Config", "ComConfig.json");

        try
        {
            using ComWinForm.ComMainForm mainForm =
                new(configurationManager, configurationFile);

            Application.Run(mainForm);
        }
        finally
        {
            Task.Run(async () =>
                await connectionManager.DisposeAsync())
                .GetAwaiter()
                .GetResult();
        }
    }
}