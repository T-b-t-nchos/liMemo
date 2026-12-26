namespace liMemo.Services;

internal sealed class DefaultTextService
{
    private readonly string _path = Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
        "liMemo", "default.txt"
    );

    public event Action<string>? Saved;

    public string Load()
    {
        try
        {
            return File.ReadAllText(_path);
        }
        catch (Exception ex) when (ex is FileNotFoundException or DirectoryNotFoundException)
        {
            return string.Empty;
        }
    }

    public void Save(string text)
    {
        Directory.CreateDirectory(Path.GetDirectoryName(_path)!);
        string temporaryPath = _path + ".tmp";
        File.WriteAllText(temporaryPath, text);
        File.Move(temporaryPath, _path, true);
        Saved?.Invoke(text);
    }
}
