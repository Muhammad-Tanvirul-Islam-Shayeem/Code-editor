using System.Windows;
using LuauStudioSimulator.App.ViewModels;

namespace LuauStudioSimulator.App.Views;

public partial class MainWindow : Window
{
    public MainWindow()
    {
        InitializeComponent();
        DataContext = new MainWindowViewModel();
    }
}
