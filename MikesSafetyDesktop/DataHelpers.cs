using Microsoft.Data.Sqlite;
using System.Data;
namespace MikesSafetyDesktop;
public static class DataHelpers
{
    public static List<string> GetEmployees(bool includeAdmins=false)
    {
        var list = new List<string>();
        using var c = new SqliteConnection($"Data Source={DatabaseService.Db}"); c.Open();
        var cmd=c.CreateCommand();
        cmd.CommandText = includeAdmins ? "SELECT Username FROM Users ORDER BY Username" : "SELECT Username FROM Users WHERE Role <> 'Admin' ORDER BY Username";
        using var r=cmd.ExecuteReader(); while(r.Read()) list.Add(r.GetString(0)); return list;
    }
    public static DataTable Query(string sql)
    {
        using var c=new SqliteConnection($"Data Source={DatabaseService.Db}"); c.Open(); var cmd=c.CreateCommand(); cmd.CommandText=sql; using var r=cmd.ExecuteReader(); var dt=new DataTable(); dt.Load(r); return dt;
    }
}
