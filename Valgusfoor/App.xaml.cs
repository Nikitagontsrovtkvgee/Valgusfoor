using Microsoft.Extensions.DependencyInjection;

namespace Valgusfoor;

public partial class App : Application
{
    public App()
    {
        InitializeComponent();

        // Указываем MainPage как главную страницу вместо AppShell
        MainPage = new MainPage();
    }
}