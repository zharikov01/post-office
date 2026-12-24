using System.Windows;
using DbEntitiesContext.Models;
using PostOfficeWpf.Infrastructure;
using PostOfficeWpf.Models;

namespace PostOfficeWpf.Views;

/// <summary>
/// Логика взаимодействия для AddressWindow.xaml
/// Окно ввода адреса для запроса 2: улица и дом из справочника отделения
/// </summary>
public partial class AddressWindow : Window
{
    // введенные данные - забирает модель представления после ShowDialog()
    public AddressDatum Datum { get; set; }

    // все дома отделения: в списке домов - дома выбранной улицы
    private List<House> _houses;


    public AddressWindow(AddressDatum datum, List<Street> streets, List<House> houses) {
        InitializeComponent();

        Datum = datum;
        _houses = houses;

        // выбор улицы заполняет список домов (CbxStreet_SelectionChanged)
        CbxStreet.ItemsSource = streets;
        CbxStreet.SelectedItem = streets.FirstOrDefault(s => s.Name == datum.Street);
        CbxBuilding.SelectedItem = _houses.FirstOrDefault(h => h.Street.Name == datum.Street
                                                         && h.Building == datum.Building);

        // фокус ввода на список улиц
        CbxStreet.Focus();
    } // AddressWindow


    // Выбрана улица: в списке домов - дома этой улицы
    private void CbxStreet_SelectionChanged(object sender, RoutedEventArgs e) {
        var street = (Street)CbxStreet.SelectedItem;
        CbxBuilding.ItemsSource = _houses.Where(h => h.StreetId == street.Id).ToList();
    } // CbxStreet_SelectionChanged


    private void BtnOk_Click(object sender, RoutedEventArgs e) {
        e.Handled = true;

        if (CbxStreet.SelectedItem == null || CbxBuilding.SelectedItem == null) {
            MessageUtils.ShowError(this, "Выберите улицу и дом.");
            return;
        } // if

        var street = (Street)CbxStreet.SelectedItem;
        var house = (House)CbxBuilding.SelectedItem;

        // получить значения полей ввода, поместить их в свойство окна
        Datum = new(street.Name, house.Building);

        DialogResult = true;
        Close();
    } // BtnOk_Click
} // class AddressWindow
