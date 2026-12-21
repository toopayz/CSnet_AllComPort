namespace CoreCOM.WinForm.Configuration;

public static class AppConfigurationPaths
{
    public static string ApplicationRootDirectory => AppContext.BaseDirectory;

    public static string ConfigurationDirectory =>
        Path.Combine(ApplicationRootDirectory, "Configurations");

    public static string ConfigurationFile =>
        Path.Combine(ConfigurationDirectory, "comconfig.json");
}