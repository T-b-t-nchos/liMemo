using Microsoft.Win32;

namespace liMemo.Services;

internal enum StartupRegistrationState
{
    NotRegistered,
    Registered,
    PathMismatch
}

internal sealed record StartupRegistrationStatus(StartupRegistrationState State, string? RegisteredPath);

internal static class StartupService
{
    private const string RunKeyPath = @"Software\Microsoft\Windows\CurrentVersion\Run";
    private const string ValueName = "liMemo";

    public static StartupRegistrationStatus GetStatus(string configuredPath)
    {
        using RegistryKey? key = Registry.CurrentUser.OpenSubKey(RunKeyPath);

        string? command = key?.GetValue(ValueName, null, RegistryValueOptions.DoNotExpandEnvironmentNames) as string;

        if (string.IsNullOrWhiteSpace(command))
        {
            return new StartupRegistrationStatus(StartupRegistrationState.NotRegistered, null);
        }

        string registeredPath = ExtractExecutablePath(Environment.ExpandEnvironmentVariables(command));

        bool registeredMatchesConfigured = PathsEqual(registeredPath, configuredPath);
        bool configuredMatchesCurrent = PathsEqual(configuredPath, Application.ExecutablePath);

        if (!registeredMatchesConfigured || !configuredMatchesCurrent)
        {
            return new StartupRegistrationStatus(StartupRegistrationState.PathMismatch, registeredPath);
        }

        return new StartupRegistrationStatus(StartupRegistrationState.Registered, registeredPath);
    }

    public static bool IsDesiredStateApplied(bool enabled, string executablePath)
    {
        try
        {
            StartupRegistrationStatus status = GetStatus(executablePath);

            if (!enabled)
            {
                return status.State == StartupRegistrationState.NotRegistered;
            }

            return status.RegisteredPath is not null && PathsEqual(status.RegisteredPath, executablePath);
        }
        catch
        {
            return false;
        }
    }

    public static void SetEnabled(bool enabled, string executablePath)
    {
        if (!enabled)
        {
            using RegistryKey? existingKey = Registry.CurrentUser.OpenSubKey(RunKeyPath, true);
            existingKey?.DeleteValue(ValueName, false);
            return;
        }

        if (string.IsNullOrWhiteSpace(executablePath))
        {
            throw new InvalidOperationException("The startup executable path must not be empty.");
        }

        if (!Path.IsPathFullyQualified(executablePath))
        {
            throw new InvalidOperationException("The startup executable path must be an absolute path.");
        }

        string fullPath = Path.GetFullPath(executablePath);

        if (!File.Exists(fullPath))
        {
            throw new FileNotFoundException("The specified startup executable does not exist.", fullPath);
        }

        using RegistryKey key = Registry.CurrentUser.CreateSubKey(RunKeyPath, true);

        key.SetValue(ValueName, $"\"{fullPath}\"", RegistryValueKind.String);
    }

    private static string ExtractExecutablePath(string command)
    {
        command = command.Trim();

        if (command.StartsWith('"'))
        {
            int closingQuote = command.IndexOf('"', 1);

            if (closingQuote >= 0)
            {
                return command[1..closingQuote];
            }
        }

        int separator = command.IndexOf(' ');

        return separator >= 0 ? command[..separator] : command;
    }

    private static bool PathsEqual(string left, string right)
    {
        if (string.IsNullOrWhiteSpace(left) || string.IsNullOrWhiteSpace(right))
        {
            return false;
        }

        try
        {
            return string.Equals(Path.GetFullPath(left), Path.GetFullPath(right), StringComparison.OrdinalIgnoreCase);
        }
        catch
        {
            return string.Equals(left, right, StringComparison.OrdinalIgnoreCase);
        }
    }
}
