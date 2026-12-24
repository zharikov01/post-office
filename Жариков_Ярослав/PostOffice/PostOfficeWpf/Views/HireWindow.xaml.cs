using System.Windows;
using DbEntitiesContext.Models;
using PostOfficeWpf.Infrastructure;
using PostOfficeWpf.Models;

namespace PostOfficeWpf.Views;

/// <summary>
/// Логика взаимодействия для HireWindow.xaml
/// Окно приема почтальона на работу: человек из People и дата приема.
/// Людей заводит оператор, заведующий выбирает из тех, кто сейчас не работает.
/// Окно проверяет только выбор, правила (дата в будущем или раньше прошлого
/// увольнения) проверяет процедура HirePostman
/// </summary>
public partial class HireWindow : Window
{
    // введенные данные - забирает модель представления после ShowDialog()
    public HireDatum Datum { get; set; }

    public List<Person> Candidates { get; set; }
    public Person? SelectedPerson { get; set; }


    public HireWindow(HireDatum datum, List<Person> candidates) {
        InitializeComponent();

        Datum = datum;

        // заполнение полей ввода
        Candidates = candidates;
        SelectedPerson = candidates.FirstOrDefault(p => p.Id == datum.PersonId);
        DpkHireDate.SelectedDate = datum.HireDate.ToDateTime(TimeOnly.MinValue);
        // При ошибке ввода не возвращать прежнюю дату
        DpkHireDate.DateValidationError += (sender, e) =>
            DpkHireDate.SelectedDate = null;

        DataContext = this;

        // фокус ввода на список людей
        CbxPerson.Focus();
    } // HireWindow


    // Собрать данные из полей ввода и закрыть окно
    private void BtnOk_Click(object sender, RoutedEventArgs e) {
        e.Handled = true;

        if (SelectedPerson == null) {
            ShowError("Выберите человека.");
            return;
        } // if

        if (DpkHireDate.SelectedDate == null) {
            ShowError("Выберите дату приема на работу.");
            return;
        } // if

        var hireDate = (DateTime)DpkHireDate.SelectedDate;

        // получить значения полей ввода, поместить их в свойство окна
        Datum = new(SelectedPerson.Id, DateOnly.FromDateTime(hireDate));

        DialogResult = true;
        Close();
    } // BtnOk_Click


    // Ошибка ввода
    private void ShowError(string message) =>
        MessageUtils.ShowError(this, message);
} // class HireWindow
