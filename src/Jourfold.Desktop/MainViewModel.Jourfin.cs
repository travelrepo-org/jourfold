using CommunityToolkit.Mvvm.Input;
using Jourfold.Infrastructure;

namespace Jourfold.Desktop;

/// <summary>
/// "Create a photo book, slideshow or video with Jourfin…" (Jourfin's docs/jourfold-integration.md §3): starts Jourfin on
/// the open trip and its variant when its launcher file says it is installed; otherwise explains Jourfin and offers its
/// releases page. Nothing is downloaded.
/// </summary>
public partial class MainViewModel
{
    /// <summary>Jourfin's releases, shown when it is not installed.</summary>
    public const string JourfinReleases = "https://github.com/travelrepo-org/jourfin/releases";

    /// <summary>Finds and starts other programs; tests replace it.</summary>
    public IExternalTools ExternalTools { get; set; } = new ExternalTools();

    [RelayCommand]
    private async Task OpenInJourfin()
    {
        if (Workspace is null) return;
        var s = Strings;
        if (ExternalTools.FindJourfin() is not { } jourfin)
        {
            if (await Interaction.ConfirmAsync(s["JourfinMissingTitle"], s["JourfinMissingBody"], s["JourfinReleases"])) Interaction.Open(JourfinReleases);
            return;
        }
        var variant = await Workspace.Git.CurrentBranchAsync();
        // Jourfin reads the latest version; changes not made into a version yet stay here until then.
        if (HasUncommitted) Interaction.Toast(s["JourfinUsesVersion"]);
        if (ExternalTools.StartJourfin(jourfin, Workspace.Repository.Root, variant, Workspace.State.Trip.Manifest.Title)) Interaction.Toast(s["JourfinStarting"]);
        else Interaction.Toast(s["JourfinCannotStart"]);
    }
}
