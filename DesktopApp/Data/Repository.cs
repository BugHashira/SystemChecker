using Microsoft.Data.Sqlite;
using System;
using System.IO;

namespace DesktopApp.Data;

public class Repository
{
    private readonly string _dbPath = Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
        "systemchecker.db");

    public Repository()
    {
        if (!File.Exists(_dbPath))
            CreateDatabase();
    }

    private void CreateDatabase()
    {
        using var conn = new SqliteConnection($"Data Source={_dbPath}");
        conn.Open();

        var cmd = conn.CreateCommand();
        cmd.CommandText = @"
            CREATE TABLE IF NOT EXISTS user_login (
                id INTEGER PRIMARY KEY AUTOINCREMENT,
                username TEXT NOT NULL,
                passwordHash TEXT NOT NULL,
                isLoggedIn INTEGER DEFAULT 0
            );

            CREATE TABLE IF NOT EXISTS system_status (
                id INTEGER PRIMARY KEY AUTOINCREMENT,
                bluetoothStatus TEXT,
                usbStatus TEXT,
                firewallStatus TEXT,
                lastUpdated TEXT
            );
        ";
        cmd.ExecuteNonQuery();
    }

    public bool ValidateLogin(string username, string passwordHash)
    {
        using var conn = new SqliteConnection($"Data Source={_dbPath}");
        conn.Open();

        var cmd = conn.CreateCommand();
        cmd.CommandText = "SELECT COUNT(1) FROM user_login WHERE username=@u AND passwordHash=@p;";
        cmd.Parameters.AddWithValue("@u", username);
        cmd.Parameters.AddWithValue("@p", passwordHash);

        var result = Convert.ToInt32(cmd.ExecuteScalar());
        return result > 0;
    }

    public void RegisterUser(string username, string passwordHash)
    {
        using var conn = new SqliteConnection($"Data Source={_dbPath}");
        conn.Open();

        var cmd = conn.CreateCommand();
        cmd.CommandText = "INSERT INTO user_login (username, passwordHash, isLoggedIn) VALUES (@u, @p, 0);";
        cmd.Parameters.AddWithValue("@u", username);
        cmd.Parameters.AddWithValue("@p", passwordHash);
        cmd.ExecuteNonQuery();
    }

    public void SetLoginStatus(bool status)
    {
        using var conn = new SqliteConnection($"Data Source={_dbPath}");
        conn.Open();
        var cmd = conn.CreateCommand();
        cmd.CommandText = "UPDATE user_login SET isLoggedIn=@s;";
        cmd.Parameters.AddWithValue("@s", status ? 1 : 0);
        cmd.ExecuteNonQuery();
    }

    public bool IsLoggedIn()
    {
        using var conn = new SqliteConnection($"Data Source={_dbPath}");
        conn.Open();
        var cmd = conn.CreateCommand();
        cmd.CommandText = "SELECT isLoggedIn FROM user_login LIMIT 1;";
        var result = cmd.ExecuteScalar();
        return result != null && Convert.ToInt32(result) == 1;
    }
}
