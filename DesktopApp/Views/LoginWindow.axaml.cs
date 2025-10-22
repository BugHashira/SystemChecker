using Avalonia.Controls;
using Avalonia.Interactivity;
using DesktopApp.Data;
using DesktopApp.Utils;

namespace DesktopApp.Views;

public partial class LoginWindow : Window
{
    private readonly Repository _repo = new();

    public LoginWindow()
    {
        InitializeComponent();
    }

    private async void OnLoginClicked(object sender, RoutedEventArgs e)
    {
        string username = UsernameBox.Text ?? "";
        string password = PasswordBox.Text ?? "";

        if (string.IsNullOrWhiteSpace(username) || string.IsNullOrWhiteSpace(password))
        {
            await MessageHelper.Show(this, "Please enter both fields.");
            return;
        }

        string hash = HashHelper.ComputeHash(password);

        if (_repo.ValidateLogin(username, hash))
        {
            _repo.SetLoginStatus(true);
            await MessageHelper.Show(this, "You are now logged in. The service will start running.");
            new DashboardWindow().Show();
            Close();
        }
        else
        {
            _repo.RegisterUser(username, hash);
            _repo.SetLoginStatus(true);
            await MessageHelper.Show(this, "New user registered and logged in.");
            new DashboardWindow().Show();
            Close();
        }
    }
}