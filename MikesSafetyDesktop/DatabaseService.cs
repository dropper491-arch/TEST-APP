using Microsoft.Data.Sqlite;
namespace MikesSafetyDesktop;
public static class DatabaseService
{
    public const string Db = "safetyapp.db";
    public static void Initialize()
    {
        using var c = new SqliteConnection($"Data Source={Db}"); c.Open();
        var cmd = c.CreateCommand();
        cmd.CommandText = @"
CREATE TABLE IF NOT EXISTS Users(Id INTEGER PRIMARY KEY AUTOINCREMENT, Username TEXT, Password TEXT, Role TEXT, Title TEXT, Email TEXT, Phone TEXT, Address TEXT, EmergencyContact TEXT, ProfilePhoto TEXT);
CREATE TABLE IF NOT EXISTS DocumentRequests(Id INTEGER PRIMARY KEY AUTOINCREMENT, EmployeeName TEXT, DocumentType TEXT, CustomType TEXT, Notes TEXT, Status TEXT, RequestedOn TEXT, UploadedFile TEXT);
CREATE TABLE IF NOT EXISTS SafetyAudits(Id INTEGER PRIMARY KEY AUTOINCREMENT, Jobsite TEXT, AuditType TEXT, Inspector TEXT, RiskLevel TEXT, PpeStatus TEXT, FallProtectionStatus TEXT, ElectricalStatus TEXT, ExcavationStatus TEXT, HousekeepingStatus TEXT, FireProtectionStatus TEXT, WeatherCondition TEXT, Notes TEXT, CreatedOn TEXT);
CREATE TABLE IF NOT EXISTS FireExtinguishers(Id INTEGER PRIMARY KEY AUTOINCREMENT, Jobsite TEXT, ExtinguisherId TEXT, Location TEXT, Type TEXT, Size TEXT, PressureStatus TEXT, PinSealStatus TEXT, TagStatus TEXT, AccessStatus TEXT, DamageStatus TEXT, InspectionResult TEXT, Notes TEXT, CreatedOn TEXT);
CREATE TABLE IF NOT EXISTS TrainingRecords(Id INTEGER PRIMARY KEY AUTOINCREMENT, EmployeeName TEXT, TrainingTopic TEXT, TrainingStatus TEXT, Instructor TEXT, TrainingDate TEXT, ExpirationDate TEXT, CertificatePath TEXT, Notes TEXT, CreatedOn TEXT);
CREATE TABLE IF NOT EXISTS ClockRecords(Id INTEGER PRIMARY KEY AUTOINCREMENT, EmployeeName TEXT, Action TEXT, Jobsite TEXT, PhotoPath TEXT, Notes TEXT, CreatedOn TEXT);
CREATE TABLE IF NOT EXISTS CustomRoles(Id INTEGER PRIMARY KEY AUTOINCREMENT, Name TEXT UNIQUE, IsSystem INTEGER DEFAULT 0, CreatedOn TEXT);
CREATE TABLE IF NOT EXISTS CustomTitles(Id INTEGER PRIMARY KEY AUTOINCREMENT, Name TEXT UNIQUE, IsSystem INTEGER DEFAULT 0, CreatedOn TEXT);

INSERT OR IGNORE INTO CustomRoles(Name,IsSystem,CreatedOn) VALUES('Admin',1,datetime('now'));
INSERT OR IGNORE INTO CustomRoles(Name,IsSystem,CreatedOn) VALUES('Safety',1,datetime('now'));
INSERT OR IGNORE INTO CustomRoles(Name,IsSystem,CreatedOn) VALUES('Foreman',1,datetime('now'));
INSERT OR IGNORE INTO CustomRoles(Name,IsSystem,CreatedOn) VALUES('Supervisor',1,datetime('now'));
INSERT OR IGNORE INTO CustomRoles(Name,IsSystem,CreatedOn) VALUES('Employee',1,datetime('now'));
INSERT OR IGNORE INTO CustomRoles(Name,IsSystem,CreatedOn) VALUES('Subcontractor',1,datetime('now'));
INSERT OR IGNORE INTO CustomRoles(Name,IsSystem,CreatedOn) VALUES('Visitor',1,datetime('now'));
INSERT OR IGNORE INTO CustomTitles(Name,IsSystem,CreatedOn) VALUES('Safety Manager',1,datetime('now'));
INSERT OR IGNORE INTO CustomTitles(Name,IsSystem,CreatedOn) VALUES('Superintendent',1,datetime('now'));
INSERT OR IGNORE INTO CustomTitles(Name,IsSystem,CreatedOn) VALUES('Assistant Superintendent',1,datetime('now'));
INSERT OR IGNORE INTO CustomTitles(Name,IsSystem,CreatedOn) VALUES('Foreman',1,datetime('now'));
INSERT OR IGNORE INTO CustomTitles(Name,IsSystem,CreatedOn) VALUES('Operator',1,datetime('now'));
INSERT OR IGNORE INTO CustomTitles(Name,IsSystem,CreatedOn) VALUES('Laborer',1,datetime('now'));
INSERT OR IGNORE INTO CustomTitles(Name,IsSystem,CreatedOn) VALUES('Truck Driver',1,datetime('now'));
INSERT OR IGNORE INTO CustomTitles(Name,IsSystem,CreatedOn) VALUES('Electrician',1,datetime('now'));
INSERT OR IGNORE INTO CustomTitles(Name,IsSystem,CreatedOn) VALUES('Plumber',1,datetime('now'));
INSERT OR IGNORE INTO CustomTitles(Name,IsSystem,CreatedOn) VALUES('Carpenter',1,datetime('now'));
INSERT OR IGNORE INTO CustomTitles(Name,IsSystem,CreatedOn) VALUES('Welder',1,datetime('now'));
INSERT OR IGNORE INTO CustomTitles(Name,IsSystem,CreatedOn) VALUES('Subcontractor',1,datetime('now'));
INSERT OR IGNORE INTO CustomTitles(Name,IsSystem,CreatedOn) VALUES('Other',1,datetime('now'));
INSERT INTO Users(Username,Password,Role,Title,Email) SELECT 'admin','admin123','Admin','Safety Manager','jaymack2350@gmail.com' WHERE NOT EXISTS(SELECT 1 FROM Users WHERE Username='admin');
INSERT INTO Users(Username,Password,Role,Title,Email) SELECT 'employee1','employee123','Employee','Laborer','employee1@example.com' WHERE NOT EXISTS(SELECT 1 FROM Users WHERE Username='employee1');
INSERT INTO Users(Username,Password,Role,Title,Email) SELECT 'foreman1','foreman123','Safety','Foreman','foreman1@example.com' WHERE NOT EXISTS(SELECT 1 FROM Users WHERE Username='foreman1');";
        cmd.ExecuteNonQuery();
    }
}
