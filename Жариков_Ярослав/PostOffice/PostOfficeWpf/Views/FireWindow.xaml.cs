using System.Windows;
using DbEntitiesContext.Models.Dto;
using PostOfficeWpf.Infrastructure;
using PostOfficeWpf.Models;

namespace PostOfficeWpf.Views;

/// <summary>
/// Логика взаимодействия для FireWindow.xaml
/// Окно выбора почтальона для увольнения: в списке - работающие почтальоны.
/// Передачу участков и отказ ("участки некому передать") выполняет процедура FirePostman
/// </summary>
public partial class FireWindow : Window
{
    // выбранный почтальон
    private ViewEmployee _postman = null!;

    public FireWindow(List<PostmanDatum> postmen) {
        InitializeComponent();

        CbxPostman.ItemsSource = postmen;

        // фокус ввода на список
        CbxPostman.Focus();
    } // FireWindow


    private void BtnOk_Click(object sender, RoutedEventArgs e) {
        e.Handled = true;

        if (CbxPostman.SelectedItem is not PostmanDatum postman) {
            MessageUtils.ShowError(this, "Выберите почтальона.");
            return;
        } // if

        _postman = postman.Postman;

        DialogResult = true;
        Close();
    } // BtnOk_Click


    public ViewEmployee GetPostman() => _postman;
} // class FireWindow
