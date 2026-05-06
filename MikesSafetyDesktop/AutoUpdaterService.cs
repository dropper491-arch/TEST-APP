using System.Diagnostics;
using System.Net.Http;
using System.Text.Json;
using System.Windows;

namespace MikesSafetyDesktop;

public class UpdateManifest
{
    public string? Version { get; set; }
    public string? DownloadUrl { get; set; }
    public string? ReleaseNotes { get; set; }
}

public static class AutoUpdaterService
{
    public static async Task CheckForUpdatesAsync(bool showNoUpdateMessage = false)
    {
        if (string.IsNullOrWhiteSpace(AppSettings.UpdateManifestUrl))
        {
            if (showNoUpdateMessage)
                MessageBox.Show("Auto-update is installed, but the update manifest URL is not set yet. Add your release update.json URL in AppSettings.cs.");
            return;
        }

        try
        {
            using var client = new HttpClient();
            client.DefaultRequestHeaders.Add("User-Agent", "MikesSafetyDesktop-Updater");
            var json = await client.GetStringAsync(AppSettings.UpdateManifestUrl);
            var manifest = JsonSerializer.Deserialize<UpdateManifest>(json, new JsonSerializerOptions { PropertyNameCaseInsensitive = true });

            if (manifest == null || string.IsNullOrWhiteSpace(manifest.Version) || string.IsNullOrWhiteSpace(manifest.DownloadUrl))
            {
                MessageBox.Show("Update manifest was found, but it is missing Version or DownloadUrl.");
                return;
            }

            if (IsNewer(manifest.Version, AppSettings.CurrentVersion))
            {
                var result = MessageBox.Show($"A new version is available.\n\nCurrent: {AppSettings.CurrentVersion}\nNew: {manifest.Version}\n\n{manifest.ReleaseNotes}\n\nOpen download page now?", "Update Available", MessageBoxButton.YesNo);
                if (result == MessageBoxResult.Yes)
                    Process.Start(new ProcessStartInfo(manifest.DownloadUrl) { UseShellExecute = true });
            }
            else if (showNoUpdateMessage)
            {
                MessageBox.Show("You are running the latest version.");
            }
        }
        catch (Exception ex)
        {
            MessageBox.Show("Update check failed: " + ex.Message);
        }
    }

    private static bool IsNewer(string online, string current)
    {
        return Version.TryParse(online, out var o) && Version.TryParse(current, out var c) && o > c;
    }
}
