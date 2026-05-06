using System.Windows;
using System.Windows.Controls;

namespace MikesSafetyDesktop;
public partial class SettingsPage : Page
{
    public SettingsPage(){ InitializeComponent(); }
    private async void CheckUpdates_Click(object sender, RoutedEventArgs e) => await AutoUpdaterService.CheckForUpdatesAsync(true);
    private async void TestCloud_Click(object sender, RoutedEventArgs e) => await CloudSyncService.TestConnectionAsync();
    private async void PushCloud_Click(object sender, RoutedEventArgs e) => await CloudSyncService.PushBasicStatusAsync();
}
