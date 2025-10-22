using Avalonia.Controls;
using Avalonia.Threading;
using Microsoft.Data.Sqlite;
using System;
using System.IO;
using System.Threading.Tasks;
using System.Timers;

namespace DesktopApp.Views;

public partial class DashboardWindow : Window
{
    private readonly string _dbPath = Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
        "systemchecker.db");
    private readonly Timer _refreshTimer = new(3000);

    public DashboardWindow()
    {
        InitializeComponent();
        _refreshTimer.Elapsed += async (_, _) => await Dispatcher.UIThread.InvokeAsync(UpdateStatus);
        _refreshTimer.Start();
    }

    private async Task UpdateStatus()
    {
        if (!File.Exists(_dbPath))
            return;

        using var conn = new SqliteConnection($"Data Source={_dbPath}");
        await conn.OpenAsync();

        var cmd = conn.CreateCommand();
        cmd.CommandText = "SELECT bluetoothStatus, usbStatus, firewallStatus, lastUpdated FROM system_status ORDER BY id DESC LIMIT 1;";

        using var reader = await cmd.ExecuteReaderAsync();
        if (await reader.ReadAsync())
        {
            BluetoothText.Text = reader.GetString(0);
            USBText.Text = reader.GetString(1);
            FirewallText.Text = reader.GetString(2);
            LastUpdatedText.Text = $"Last updated: {reader.GetString(3)}";
        }
    }
}
