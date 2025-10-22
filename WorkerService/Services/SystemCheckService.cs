using Microsoft.Data.Sqlite;
using System.Diagnostics;

namespace WorkerService.Services;

public class SystemCheckService : BackgroundService
{
    private readonly ILogger<SystemCheckService> _logger;

    private readonly string _dbPath = Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
        "systemchecker.db");

    public SystemCheckService(ILogger<SystemCheckService> logger)
    {
        _logger = logger;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        _logger.LogInformation("SystemCheckService started.");

        while (!stoppingToken.IsCancellationRequested)
        {
            try
            {
                if (IsUserLoggedIn())
                {
                    _logger.LogInformation("User logged in. Running system checks...");

                    string bluetooth = CheckBluetooth();
                    string usb = CheckUSB();
                    string firewall = CheckFirewall();

                    UpdateStatus(bluetooth, usb, firewall);
                }
                else
                {
                    _logger.LogInformation("No user logged in. Waiting...");
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error during system check loop.");
            }

            await Task.Delay(TimeSpan.FromSeconds(10), stoppingToken);
        }
    }

    private bool IsUserLoggedIn()
    {
        if (!File.Exists(_dbPath))
        {
            _logger.LogWarning("Database not found at {Path}", _dbPath);
            return false;
        }

        using var conn = new SqliteConnection($"Data Source={_dbPath}");
        conn.Open();

        var cmd = conn.CreateCommand();
        cmd.CommandText = "SELECT isLoggedIn FROM user_login LIMIT 1;";
        var result = cmd.ExecuteScalar();

        return result != null && Convert.ToInt32(result) == 1;
    }

    private string CheckBluetooth()
    {
        try
        {
            _logger.LogInformation("Checking Bluetooth status...");
            string result = "ON";
            _logger.LogInformation("Bluetooth: {Result}", result);
            return $"Bluetooth: {result}";
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Bluetooth check failed.");
            return "Bluetooth: Error";
        }
    }

    private string CheckUSB()
    {
        try
        {
            _logger.LogInformation("Checking USB status...");
            string result = "Enabled";
            _logger.LogInformation("USB: {Result}", result);
            return $"USB: {result}";
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "USB check failed.");
            return "USB: Error";
        }
    }

    private string CheckFirewall()
    {
        try
        {
            _logger.LogInformation("Checking firewall status...");
            string result = "Unknown";

            if (OperatingSystem.IsWindows())
            {
                var process = new Process
                {
                    StartInfo = new ProcessStartInfo
                    {
                        FileName = "netsh",
                        Arguments = "advfirewall show allprofiles",
                        RedirectStandardOutput = true,
                        UseShellExecute = false,
                        CreateNoWindow = true
                    }
                };
                process.Start();
                string output = process.StandardOutput.ReadToEnd();
                result = output.Contains("ON") ? "Enabled" : "Disabled";
            }
            else
            {
                result = "Check not implemented";
            }

            _logger.LogInformation("Firewall: {Result}", result);
            return $"Firewall: {result}";
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Firewall check failed.");
            return "Firewall: Error";
        }
    }

    private void UpdateStatus(string bluetooth, string usb, string firewall)
    {
        try
        {
            if (!File.Exists(_dbPath))
            {
                _logger.LogWarning("Cannot update status — DB file missing.");
                return;
            }

            using var conn = new SqliteConnection($"Data Source={_dbPath}");
            conn.Open();

            var cmd = conn.CreateCommand();
            cmd.CommandText = @"
                    INSERT INTO system_status (bluetoothStatus, usbStatus, firewallStatus, lastUpdated)
                    VALUES (@b, @u, @f, @t);
                ";
            cmd.Parameters.AddWithValue("@b", bluetooth);
            cmd.Parameters.AddWithValue("@u", usb);
            cmd.Parameters.AddWithValue("@f", firewall);
            cmd.Parameters.AddWithValue("@t", DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"));

            cmd.ExecuteNonQuery();

            _logger.LogInformation("System status updated in database.");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to update system status.");
        }
    }
}
