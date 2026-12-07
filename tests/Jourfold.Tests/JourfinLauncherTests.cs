using System.Text.Json.Nodes;
using Avalonia.Headless.XUnit;
using Jourfold.Desktop;
using Jourfold.Infrastructure;
using TravelRepo.Core;
using TravelRepo.Git;
using TravelRepo.Repository;
using Xunit;
namespace Jourfold.Tests;

/// <summary>"Create a photo book … with Jourfin": found through Jourfin's launcher file, started on the trip and its variant.</summary>
public sealed class JourfinLauncherTests : IDisposable
{
    private readonly string root = Path.Combine(Path.GetTempPath(), "jourfold-jourfin-" + Guid.NewGuid());
    public void Dispose() => TestFiles.Delete(root);

    private string Launcher(JsonObject json)
    {
        var home = Path.Combine(root, "jourfin-data"); Directory.CreateDirectory(home);
        File.WriteAllText(Path.Combine(home, "launcher.json"), json.ToJsonString());
        return home;
    }

    private string FakeProgram()
    {
        var program = Path.Combine(root, "bin", OperatingSystem.IsWindows() ? "Jourfin.Desktop.exe" : "Jourfin.Desktop");
        Directory.CreateDirectory(Path.GetDirectoryName(program)!); File.WriteAllText(program, "");
        return program;
    }

    [Fact]
    public void TheLauncherFileIsTheOnlyWayJourfinIsFoundAndAStaleOneCountsAsNotInstalled()
    {
        Assert.Null(new ExternalTools(Path.Combine(root, "nothing")).FindJourfin());
        var program = FakeProgram();
        var home = Launcher(new JsonObject { ["version"] = "0.3.0", ["executable"] = program, ["protocol"] = 1, ["capabilities"] = new JsonArray("from-trip", "open-project") });
        var found = new ExternalTools(home).FindJourfin();
        Assert.Equal((program, "0.3.0", 1), (found!.Executable, found.Version, found.Protocol));

        // A program that is gone, an unknown protocol, or no trip capability: not installed.
        Launcher(new JsonObject { ["version"] = "0.3.0", ["executable"] = Path.Combine(root, "gone"), ["protocol"] = 1, ["capabilities"] = new JsonArray("from-trip") });
        Assert.Null(new ExternalTools(home).FindJourfin());
        Launcher(new JsonObject { ["version"] = "0.3.0", ["executable"] = program, ["protocol"] = 0, ["capabilities"] = new JsonArray("from-trip") });
        Assert.Null(new ExternalTools(home).FindJourfin());
        Launcher(new JsonObject { ["version"] = "0.3.0", ["executable"] = program, ["protocol"] = 1, ["capabilities"] = new JsonArray("open-project") });
        Assert.Null(new ExternalTools(home).FindJourfin());
        File.WriteAllText(Path.Combine(home, "launcher.json"), "{ not json");
        Assert.Null(new ExternalTools(home).FindJourfin());

        // Arguments are an array, never a command line: a title with quotes and spaces stays one argument.
        Assert.Equal(["--from-trip", "/trips/Spring in Japan", "--variant", "main", "--title", "Spring \"in\" Japan"], ExternalTools.Arguments("/trips/Spring in Japan", "main", "Spring \"in\" Japan"));
        Assert.Equal(["--from-trip", "/trips/a"], ExternalTools.Arguments("/trips/a", null, null));
    }

    private sealed class FakeTools(JourfinInstall? install) : IExternalTools
    {
        public List<(string Trip, string? Variant, string? Title)> Started { get; } = [];
        public JourfinInstall? FindJourfin() => install;
        public bool StartJourfin(JourfinInstall jourfin, string trip, string? variant, string? title) { Started.Add((trip, variant, title)); return true; }
    }

    [AvaloniaFact]
    public async Task TheTripOpensInJourfinWithItsVariantOrTheReleasesPageIsOffered()
    {
        var repository = new TravelRepository(Path.Combine(root, "trip")); await repository.InitializeAsync(Entity.CreateTrip("Spring in Japan", "en", "Asia/Tokyo"));
        await new GitRepository(repository, new GitCliBackend()).InitializeAsync("Alex", "alex@example.invalid");
        using var store = new LocalStore(Path.Combine(root, "local")); var interaction = new TestInteraction();
        using var m = new MainViewModel(store, new GitCliBackend(), new OsSecretStore(), interaction);
        await m.OpenAsync(repository.Root);
        Assert.Contains(m.PaletteSearch("Jourfin"), c => c.Id == "command:Jourfin");

        // Not installed: an explanation, and the releases page only when asked (the test interaction agrees).
        m.ExternalTools = new FakeTools(null);
        await m.OpenInJourfinCommand.ExecuteAsync(null);
        Assert.Equal([MainViewModel.JourfinReleases], interaction.Opened);

        // Installed: started on the trip's folder with its variant and title.
        var tools = new FakeTools(new JourfinInstall("/opt/jourfin/Jourfin.Desktop", "0.3.0", 1, ["from-trip"]));
        m.ExternalTools = tools;
        await m.OpenInJourfinCommand.ExecuteAsync(null);
        var (trip, variant, title) = Assert.Single(tools.Started);
        Assert.Equal((repository.Root, "Spring in Japan"), (trip, title));
        Assert.Equal(await m.Workspace!.Git.CurrentBranchAsync(), variant);
        Assert.Contains(m.Strings["JourfinStarting"], interaction.Toasts);
    }
}
