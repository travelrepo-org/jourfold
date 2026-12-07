using System.Diagnostics;
using System.Text.Json;

namespace Jourfold.Infrastructure;

/// <summary>An installed Jourfin, as its launcher file describes it (Jourfin's docs/jourfold-integration.md §1).</summary>
/// <param name="Executable">The program to start.</param>
/// <param name="Version">Its version.</param>
/// <param name="Protocol">The argument set it understands.</param>
/// <param name="Capabilities">What it accepts, such as <c>from-trip</c>.</param>
public sealed record JourfinInstall(string Executable, string Version, int Protocol, IReadOnlyList<string> Capabilities);

/// <summary>Other programs Jourfold works with. Only Jourfin so far; nothing of theirs is referenced at build time.</summary>
public interface IExternalTools
{
    /// <summary>Jourfin, when its launcher file names a program that exists and takes a trip; otherwise null.</summary>
    JourfinInstall? FindJourfin();

    /// <summary>Starts Jourfin on a trip; false when it could not be started.</summary>
    /// <param name="jourfin">The install.</param>
    /// <param name="trip">The trip's folder.</param>
    /// <param name="variant">The variant (branch) to read, or null for the checked-out one.</param>
    /// <param name="title">The trip's title, for the new project.</param>
    bool StartJourfin(JourfinInstall jourfin, string trip, string? variant, string? title);
}

/// <summary>
/// Finds Jourfin through the launcher file it writes on every start, the single mechanism on every platform: no
/// registry scanning, no PATH guessing. A file whose program is gone counts as not installed.
/// </summary>
/// <param name="dataHome">Jourfin's data folder; null for the platform's (tests pass a temporary one).</param>
public sealed class ExternalTools(string? dataHome = null) : IExternalTools
{
    /// <summary>The newest protocol this Jourfold speaks.</summary>
    public const int Protocol = 1;

    /// <summary>
    /// Jourfin's data folder: <c>$XDG_DATA_HOME/jourfin</c> on Linux, <c>~/Library/Application Support/Jourfin</c> on
    /// macOS, <c>%LOCALAPPDATA%\Jourfin</c> on Windows.
    /// </summary>
    public static string JourfinDataHome()
    {
        var home = Environment.GetFolderPath(Environment.SpecialFolder.UserProfile);
        if (OperatingSystem.IsLinux() || OperatingSystem.IsFreeBSD())
        {
            var xdg = Environment.GetEnvironmentVariable("XDG_DATA_HOME");
            return Path.Combine(string.IsNullOrEmpty(xdg) ? Path.Combine(home, ".local", "share") : xdg, "jourfin");
        }
        if (OperatingSystem.IsMacOS()) return Path.Combine(home, "Library", "Application Support", "Jourfin");
        return Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "Jourfin");
    }

    /// <inheritdoc />
    public JourfinInstall? FindJourfin()
    {
        var path = Path.Combine(dataHome ?? JourfinDataHome(), "launcher.json");
        if (!File.Exists(path)) return null;
        try
        {
            using var json = JsonDocument.Parse(File.ReadAllText(path));
            var root = json.RootElement;
            var executable = root.GetProperty("executable").GetString();
            var protocol = root.TryGetProperty("protocol", out var p) && p.TryGetInt32(out var n) ? n : 0;
            var capabilities = root.TryGetProperty("capabilities", out var c) && c.ValueKind == JsonValueKind.Array ? c.EnumerateArray().Select(x => x.GetString()).OfType<string>().ToList() : [];
            if (string.IsNullOrEmpty(executable) || !File.Exists(executable) || protocol < 1 || !capabilities.Contains("from-trip")) return null;
            return new JourfinInstall(executable, root.TryGetProperty("version", out var v) ? v.GetString() ?? "" : "", protocol, capabilities);
        }
        catch (Exception e) when (e is JsonException or IOException or UnauthorizedAccessException or KeyNotFoundException or InvalidOperationException)
        {
            return null;
        }
    }

    /// <summary>The arguments of protocol 1: <c>--from-trip &lt;folder&gt; [--variant &lt;branch&gt;] [--title &lt;title&gt;]</c>.</summary>
    /// <param name="trip">The trip's folder.</param>
    /// <param name="variant">The variant, if any.</param>
    /// <param name="title">The title, if any.</param>
    public static IReadOnlyList<string> Arguments(string trip, string? variant, string? title)
    {
        var args = new List<string> { "--from-trip", trip };
        if (!string.IsNullOrEmpty(variant)) args.AddRange(["--variant", variant]);
        if (!string.IsNullOrEmpty(title)) args.AddRange(["--title", title]);
        return args;
    }

    /// <inheritdoc />
    public bool StartJourfin(JourfinInstall jourfin, string trip, string? variant, string? title)
    {
        var info = new ProcessStartInfo(jourfin.Executable) { UseShellExecute = false };
        foreach (var arg in Arguments(trip, variant, title)) info.ArgumentList.Add(arg);
        try
        {
            using var process = Process.Start(info);
            return process is not null;
        }
        catch (Exception e) when (e is System.ComponentModel.Win32Exception or InvalidOperationException or IOException)
        {
            return false;
        }
    }
}
