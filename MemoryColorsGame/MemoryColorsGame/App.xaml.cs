using MemoryColorsGame.Views;

namespace MemoryColorsGame;

public partial class App : Application
{
    public App()
    {
        InitializeComponent();
        MainPage = new AppShell();
    }
}