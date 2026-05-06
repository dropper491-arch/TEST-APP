using System.Net.Http;
using System.Text;
using System.Text.Json;
using System.Windows;

namespace MikesSafetyDesktop;

public static class CloudSyncService
{
    public static bool IsConfigured => !string.IsNullOrWhiteSpace(AppSettings.CloudApiBaseUrl) && !string.IsNullOrWhiteSpace(AppSettings.CloudApiKey);

    public static async Task TestConnectionAsync()
    {
        if (!IsConfigured)
        {
            MessageBox.Show("Cloud sync is installed, but not configured yet. Add CloudApiBaseUrl and CloudApiKey in AppSettings.cs after you create your cloud backend.");
            return;
        }

        try
        {
            using var client = new HttpClient();
            client.DefaultRequestHeaders.Add("X-Api-Key", AppSettings.CloudApiKey);
            var response = await client.GetAsync(AppSettings.CloudApiBaseUrl.TrimEnd('/') + "/health");
            MessageBox.Show(response.IsSuccessStatusCode ? "Cloud connection successful." : $"Cloud responded with status: {response.StatusCode}");
        }
        catch (Exception ex)
        {
            MessageBox.Show("Cloud connection failed: " + ex.Message);
        }
    }

    public static async Task PushBasicStatusAsync()
    {
        if (!IsConfigured)
        {
            MessageBox.Show("Cloud sync is not configured yet.");
            return;
        }

        try
        {
            using var client = new HttpClient();
            client.DefaultRequestHeaders.Add("X-Api-Key", AppSettings.CloudApiKey);
            var payload = new { app = AppSettings.AppName, version = AppSettings.CurrentVersion, adminEmail = AppSettings.AdminEmail, timestamp = DateTime.Now };
            var content = new StringContent(JsonSerializer.Serialize(payload), Encoding.UTF8, "application/json");
            var response = await client.PostAsync(AppSettings.CloudApiBaseUrl.TrimEnd('/') + "/sync/status", content);
            MessageBox.Show(response.IsSuccessStatusCode ? "Cloud sync test pushed successfully." : $"Cloud sync failed: {response.StatusCode}");
        }
        catch (Exception ex)
        {
            MessageBox.Show("Cloud sync failed: " + ex.Message);
        }
    }
}
