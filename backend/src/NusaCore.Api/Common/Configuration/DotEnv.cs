namespace NusaCore.Api.Common.Configuration;

public static class DotEnv
{
    public const string DisableVariable = "NUSACORE_DISABLE_DOTENV";

    public static string? Load(string? startDirectory = null)
    {
        if (Environment.GetEnvironmentVariable(DisableVariable) == "true") return null;

        var dir = new DirectoryInfo(startDirectory ?? Directory.GetCurrentDirectory());
        while (dir is not null && !File.Exists(Path.Combine(dir.FullName, ".env")))
            dir = dir.Parent;
        if (dir is null) return null;

        var path = Path.Combine(dir.FullName, ".env");
        foreach (var raw in File.ReadAllLines(path))
        {
            var line = raw.Trim();
            if (line.Length == 0 || line.StartsWith('#')) continue;
            var eq = line.IndexOf('=');
            if (eq <= 0) continue;

            var key = line[..eq].Trim();
            var value = line[(eq + 1)..].Trim();
            if (value.Length >= 2 && (value[0] == '"' || value[0] == '\'') && value[^1] == value[0])
                value = value[1..^1];

            if (Environment.GetEnvironmentVariable(key) is null)
                Environment.SetEnvironmentVariable(key, value);
        }
        return path;
    }
}