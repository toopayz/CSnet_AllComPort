using ComCore.Services;

namespace ComWinForm
{
    internal static class Program
    {
        /// <summary>
        ///  The main entry point for the application.
        /// </summary>
        [STAThread]
        static async Task Main()
        {
            // To customize application configuration such as set high DPI settings or default font,
            // see https://aka.ms/applicationconfiguration.
            ApplicationConfiguration.Initialize();
            await using ComConnectionManager connectionManager = new();
            ComConfigurationManager configurationManager = new(connectionManager);
            Application.Run(new ComMainForm(configurationManager));
        }
    }
}

