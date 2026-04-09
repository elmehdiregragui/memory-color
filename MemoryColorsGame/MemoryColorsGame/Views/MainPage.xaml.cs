using MemoryColorsGame.ViewModels;

namespace MemoryColorsGame.Views;

public partial class MainPage : ContentPage
{
    public MainPage()
    {
        InitializeComponent();
        BindingContext = new GameViewModel();
    }

}