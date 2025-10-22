using Avalonia.Controls;
using Avalonia.Layout;
using Avalonia.Media;
using System.Threading.Tasks;

namespace DesktopApp.Utils;

public static class MessageHelper
{
    public static async Task Show(Window owner, string message, string title = "Info")
    {
        var dialog = new Window
        {
            Title = title,
            Width = 300,
            Height = 150,
            WindowStartupLocation = WindowStartupLocation.CenterOwner
        };

        var okButton = new Button
        {
            Content = "OK",
            HorizontalAlignment = HorizontalAlignment.Center,
            Width = 60
        };

        okButton.Click += (_, _) => dialog.Close();

        var content = new StackPanel
        {
            Margin = new Avalonia.Thickness(20),
            Children =
                {
                    new TextBlock
                    {
                        Text = message,
                        TextWrapping = TextWrapping.Wrap,
                        Margin = new Avalonia.Thickness(0,0,0,10)
                    },
                    okButton
                }
        };

        dialog.Content = content;
        await dialog.ShowDialog(owner);
    }
}