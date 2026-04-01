using System.Windows;
using ChessApp.ViewModels;

namespace ChessApp;

public partial class MainWindow : Window
{
    public MainWindow()
    {
        InitializeComponent();
        DataContext = new MainViewModel();
    }
}
