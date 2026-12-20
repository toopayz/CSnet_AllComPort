
namespace CoreCOM.WinForm.Configuration;

public static class AppConfigurationPaths
{
    public static string ApplicationName { get; set; } = "CoreCOM.WinForm";

    public static string ConfigurationFile =>
        Path.Combine(
            Environment.GetFolderPath(
                Environment.SpecialFolder.LocalApplicationData),
            ApplicationName,
            "comconfig.json");
}
