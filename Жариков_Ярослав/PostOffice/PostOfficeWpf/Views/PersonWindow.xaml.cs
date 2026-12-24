using System.Windows;
using PostOfficeWpf.Infrastructure;
using PostOfficeWpf.Models;

namespace PostOfficeWpf.Views;

/// <summary>
/// Логика взаимодействия для PersonWindow.xaml
/// Окно выбора фамилии, имени, отчества для запроса 3
/// </summary>
public partial class PersonWindow : Window
{
    // выбранное ФИО - забирает модель представления после ShowDialog()
    public PersonDatum Datum { get; set; }


    public PersonWindow(PersonDatum datum, List<PersonDatum> people) {
        InitializeComponent();

        Datum = datum;
        CbxPerson.ItemsSource = people;
        CbxPerson.SelectedItem = people.FirstOrDefault(person => person == datum);

        CbxPerson.Focus();
    } // PersonWindow


    private void BtnOk_Click(object sender, RoutedEventArgs e) {
        e.Handled = true;

        if (CbxPerson.SelectedItem is not PersonDatum person) {
            MessageUtils.ShowError(this, "Выберите ФИО подписчика.");
            return;
        } // if

        Datum = person;

        DialogResult = true;
        Close();
    } // BtnOk_Click
} // class PersonWindow
