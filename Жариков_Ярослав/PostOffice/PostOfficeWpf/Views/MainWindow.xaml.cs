using System.Windows;
using DbEntitiesContext.Controllers;
using PostOfficeWpf.ViewModels;

namespace PostOfficeWpf.Views;

/// <summary>
/// Interaction logic for MainWindow.xaml
/// </summary>
public partial class MainWindow : Window
{
    private AppViewModel _appViewModel;

    public MainWindow() {
        InitializeComponent();

        // привязка данных окна к классу AppViewModel -
        // реализация связи между View и ViewModel
        _appViewModel = new AppViewModel(this, new QueriesController(), new PostController());
        DataContext = _appViewModel;
    } // MainWindow
} // class MainWindow
