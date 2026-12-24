using System.Windows;
using DbEntitiesContext.Models.Dto;
using PostOfficeWpf.Infrastructure;
using PostOfficeWpf.Models;

namespace PostOfficeWpf.Views;

/// <summary>
/// Логика взаимодействия для ReceiptAdditionWindow.xaml
/// Окно ввода следующего издания для квитанции, выданной сегодня.
/// Окно проверяет только формат ввода, правила проверяет
/// процедура AddPublicationToReceipt
/// </summary>
public partial class ReceiptAdditionWindow : Window
{
    // введенные данные - забирает модель представления после ShowDialog()
    public ReceiptAdditionDatum Datum { get; set; }

    public List<string> ReceiptNumbers { get; set; }
    public List<ViewPublication> Publications { get; set; }
    public ViewPublication? SelectedPublication { get; set; }

    // Строки проверяем при нажатии "Добавить"
    public string ReceiptNumber { get; set; }
    public string DurationText { get; set; }
    public string CopiesText { get; set; }

    public ReceiptAdditionWindow(ReceiptAdditionDatum datum, List<ViewPublication> publications,
                                 List<string> receiptNumbers) {
        InitializeComponent();

        Datum = datum;

        ReceiptNumbers = receiptNumbers;
        ReceiptNumber = datum.ReceiptNumber;
        Publications = publications;
        SelectedPublication = publications.FirstOrDefault(p => p.PubIndex == datum.PubIndex);
        DpkStartDate.SelectedDate = datum.StartDate.ToDateTime(TimeOnly.MinValue);
        // При ошибке ввода не возвращать прежнюю дату
        DpkStartDate.DateValidationError += (sender, e) =>
            DpkStartDate.SelectedDate = null;
        DurationText = $"{datum.Duration}";
        CopiesText = $"{datum.Copies}";

        DataContext = this;

        // фокус ввода на выбор издания
        CbxPublication.Focus();
    } // ReceiptAdditionWindow


    // Собрать данные из полей ввода и закрыть окно
    private void BtnOk_Click(object sender, RoutedEventArgs e) {
        e.Handled = true;

        if (string.IsNullOrWhiteSpace(ReceiptNumber)) {
            ShowError("Введите номер квитанции.");
            return;
        } // if

        if (SelectedPublication == null) {
            ShowError("Выберите издание.");
            return;
        } // if

        if (DpkStartDate.SelectedDate == null) {
            ShowError("Выберите дату начала подписки.");
            return;
        } // if
        var startDate = (DateTime)DpkStartDate.SelectedDate;

        bool isOk = int.TryParse(DurationText, out int duration);
        if (!isOk) {
            ShowError("Введен некорректный срок подписки.");
            return;
        } // if

        isOk = int.TryParse(CopiesText, out int copies);
        if (!isOk) {
            ShowError("Введено некорректное количество экземпляров.");
            return;
        } // if

        // получить значения полей ввода, поместить их в свойство окна
        Datum = new(
            ReceiptNumber, SelectedPublication.PubIndex,
            DateOnly.FromDateTime(startDate), duration, copies
        );

        DialogResult = true;
        Close();
    } // BtnOk_Click


    // Ошибка формата ввода
    private void ShowError(string message) =>
        MessageUtils.ShowError(this, message);
} // class ReceiptAdditionWindow
