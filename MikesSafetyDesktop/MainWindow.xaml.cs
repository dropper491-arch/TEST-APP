using System.Windows;
namespace MikesSafetyDesktop;
public partial class MainWindow : Window
{
    public MainWindow(){ InitializeComponent(); DatabaseService.Initialize(); MainFrame.Navigate(new DashboardPage()); _ = AutoUpdaterService.CheckForUpdatesAsync(false); }
    private void Dashboard_Click(object s, RoutedEventArgs e)=>MainFrame.Navigate(new DashboardPage());
    private void Weather_Click(object s, RoutedEventArgs e)=>MainFrame.Navigate(new WeatherPage());
    private void RequestDocument_Click(object s, RoutedEventArgs e)=>MainFrame.Navigate(new RequestDocumentPage());
    private void DocRequests_Click(object s, RoutedEventArgs e)=>MainFrame.Navigate(new DocumentRequestsPage());
    private void FireExt_Click(object s, RoutedEventArgs e)=>MainFrame.Navigate(new FireExtinguisherPage());
    private void Training_Click(object s, RoutedEventArgs e)=>MainFrame.Navigate(new TrainingRecordsPage());
    private void Clock_Click(object s, RoutedEventArgs e)=>MainFrame.Navigate(new ClockPage());
    private void Audits_Click(object s, RoutedEventArgs e)=>MainFrame.Navigate(new SafetyAuditPage());
    private void Employees_Click(object s, RoutedEventArgs e)=>MainFrame.Navigate(new EmployeeProfilesPage());
    private void RoleTitleManager_Click(object s, RoutedEventArgs e)=>MainFrame.Navigate(new RoleTitleManagerPage());
    private void Reports_Click(object s, RoutedEventArgs e)=>MainFrame.Navigate(new ReportsPage());
    private void Settings_Click(object s, RoutedEventArgs e)=>MainFrame.Navigate(new SettingsPage());
}
