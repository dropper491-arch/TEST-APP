using Microsoft.Data.Sqlite; using System; using System.Windows; using System.Windows.Controls;
namespace MikesSafetyDesktop;
public partial class RoleTitleManagerPage : Page
{
    public RoleTitleManagerPage(){ InitializeComponent(); Load(); }
    void Load(){ RolesGrid.ItemsSource=DataHelpers.Query("SELECT Name AS Role, CASE IsSystem WHEN 1 THEN 'Default' ELSE 'Custom' END AS Type, CreatedOn FROM CustomRoles ORDER BY Name").DefaultView; TitlesGrid.ItemsSource=DataHelpers.Query("SELECT Name AS Title, CASE IsSystem WHEN 1 THEN 'Default' ELSE 'Custom' END AS Type, CreatedOn FROM CustomTitles ORDER BY Name").DefaultView; }
    private void AddRole_Click(object sender, RoutedEventArgs e){ AddValue("CustomRoles", NewRoleBox.Text, "role"); NewRoleBox.Clear(); Load(); }
    private void AddTitle_Click(object sender, RoutedEventArgs e){ AddValue("CustomTitles", NewTitleBox.Text, "job title"); NewTitleBox.Clear(); Load(); }
    void AddValue(string table, string value, string label)
    {
        value=(value??"").Trim();
        if(string.IsNullOrWhiteSpace(value)){ MessageBox.Show($"Enter a {label} first."); return; }
        using var c=new SqliteConnection($"Data Source={DatabaseService.Db}"); c.Open();
        var cmd=c.CreateCommand(); cmd.CommandText=$"INSERT OR IGNORE INTO {table}(Name,IsSystem,CreatedOn) VALUES($name,0,$created)";
        cmd.Parameters.AddWithValue("$name", value); cmd.Parameters.AddWithValue("$created", DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"));
        int rows=cmd.ExecuteNonQuery(); Status.Text=rows>0?$"Added {label}: {value}":$"That {label} already exists: {value}";
    }
}
