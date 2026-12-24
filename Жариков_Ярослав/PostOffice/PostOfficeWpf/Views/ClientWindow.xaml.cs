using System.Windows;
using DbEntitiesContext.Models;
using PostOfficeWpf.Infrastructure;
using PostOfficeWpf.Models;

namespace PostOfficeWpf.Views;

/// <summary>
/// Логика взаимодействия для ClientWindow.xaml
/// Окно ввода данных клиента без оформления подписки.
/// </summary>
public partial class ClientWindow : Window
{
    // введенные данные - забирает модель представления после ShowDialog()
    public SubscriberDatum Datum { get; set; }

    public string Surname { get; set; }
    public string FirstName { get; set; }
    public string Patronymic { get; set; }
    public string Passport { get; set; }
    public string Login { get; set; }
    public string FlatText { get; set; }

    private readonly List<House> _houses;


    public ClientWindow(SubscriberDatum datum, List<Street> streets, List<House> houses) {
        _houses = houses;
        InitializeComponent();

        Datum = datum;
        Surname = datum.Surname;
        FirstName = datum.Name;
        Patronymic = datum.Patronymic;
        Passport = datum.Passport;
        Login = datum.Login;
        PbxPassword.Password = datum.Password;

        CbxStreet.ItemsSource = streets;
        CbxStreet.SelectedItem = streets.FirstOrDefault(s => s.Name == datum.Street);
        CbxBuilding.SelectedItem = _houses.FirstOrDefault(h => h.Street.Name == datum.Street
                                                         && h.Building == datum.Building);
        FlatText = $"{datum.Flat}";

        DataContext = this;
        TbxSurname.Focus();
    } // ClientWindow


    // Выбрана улица: в списке домов - дома этой улицы.
    private void CbxStreet_SelectionChanged(object sender, RoutedEventArgs e) {
        if (CbxStreet.SelectedItem is Street street) {
            CbxBuilding.ItemsSource = _houses.Where(h => h.StreetId == street.Id).ToList();
        } else {
            CbxBuilding.ItemsSource = null;
        } // if
    } // CbxStreet_SelectionChanged


    private void BtnOk_Click(object sender, RoutedEventArgs e) {
        e.Handled = true;

        if (CbxStreet.SelectedItem is not Street street || CbxBuilding.SelectedItem is not House house) {
            ShowError("Выберите улицу и дом.");
            return;
        } // if

        if (!int.TryParse(FlatText, out int flat) || flat < 0) {
            ShowError("Введен некорректный номер квартиры.");
            return;
        } // if

        Datum = new(
            Surname, FirstName, Patronymic,
            Passport, Login, PbxPassword.Password,
            street.Name, house.Building, flat
        );

        DialogResult = true;
        Close();
    } // BtnOk_Click


    private void ShowError(string message) =>
        MessageUtils.ShowError(this, message);
} // class ClientWindow
