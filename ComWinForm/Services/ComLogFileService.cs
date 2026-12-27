namespace ComWinForm.Services;

public sealed class ComLogFileService
{
    private readonly object _syncLock = new();
    private readonly string _logDirectory;
    private readonly string _connectionId;
    private string _currentLogFilePath;

    public string CurrentLogFilePath
    {
        get
        {
            lock (_syncLock)
                return _currentLogFilePath;
        }
    }

    public ComLogFileService(string applicationRoot, string connectionId)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(applicationRoot);
        ArgumentException.ThrowIfNullOrWhiteSpace(connectionId);

        _logDirectory = Path.Combine(Path.GetFullPath(applicationRoot), "ComLog");

        _connectionId = string.Concat(
            connectionId.Select(c =>
                Path.GetInvalidFileNameChars().Contains(c) ? '_' : c));

        Directory.CreateDirectory(_logDirectory);

        _currentLogFilePath = CreateUniqueLogFilePath();
    }

    private string CreateUniqueLogFilePath()
    {
        string timestamp = DateTime.Now.ToString("yyyyMMdd-HHmmss");
        string baseName = $"{timestamp}-{_connectionId}";
        string path = Path.Combine(_logDirectory, $"{baseName}.txt");
        int counter = 1;

        while (File.Exists(path) ||
               string.Equals(
                   path,
                   _currentLogFilePath,
                   StringComparison.OrdinalIgnoreCase))
        {
            path = Path.Combine(
                _logDirectory,
                $"{baseName}-{counter++}.txt");
        }

        return path;
    }

    public void CreateNewLog()
    {
        lock (_syncLock)
        {
            _currentLogFilePath = CreateUniqueLogFilePath();
        }
    }

    public void Append(byte[] data, DateTime timestamp, string receiveMode, string encodingName)
    {
        ArgumentNullException.ThrowIfNull(data);
        ArgumentException.ThrowIfNullOrWhiteSpace(receiveMode);
        ArgumentException.ThrowIfNullOrWhiteSpace(encodingName);

        string content = receiveMode.Equals(
            "HEX",
            StringComparison.OrdinalIgnoreCase)
            ? Convert.ToHexString(data)
            : System.Text.Encoding.GetEncoding(encodingName).GetString(data);

        lock (_syncLock)
        {
            using StreamWriter writer = new(
                _currentLogFilePath,
                append: true,
                encoding: new System.Text.UTF8Encoding(false));

            writer.Write($"[{timestamp:yyyy-MM-dd HH:mm:ss.fff}] ");
            writer.WriteLine(content);
        }
    }
}