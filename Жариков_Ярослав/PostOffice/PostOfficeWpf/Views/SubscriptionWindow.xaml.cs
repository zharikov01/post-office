using System.Windows;
using DbEntitiesContext.Models.Dto;
using PostOfficeWpf.Infrastructure;
using PostOfficeWpf.Models;

namespace PostOfficeWpf.Views;

/// <summary>
/// Логика взаимодействия для SubscriptionWindow.xaml
/// Окно ввода данных для оформления подписки: выбор подписчика и первого издания.
/// Окно проверяет только формат ввода (числа, дата, выбор в списках),
/// правила оформления проверяет процедура CreateSubscription
/// </summary>
public partial class SubscriptionWindow : Window
{
    // введенные данные - забирает модель представления после ShowDialog()
    public SubscriptionDatum Datum { get; set; }

    public List<SubscriptionClient> Subscribers { get; set; }
    public List<ViewPublication> Publications { get; set; }
    public SubscriptionClient? SelectedSubscriber { get; set; }
    public ViewPublication? SelectedPublication { get; set; }

    // Строки проверяем при нажатии "Оформить"
    public string DurationText { get; set; }
    public string CopiesText { get; set; }

    public SubscriptionWindow(SubscriptionDatum datum, List<SubscriptionClient> subscribers,
        List<ViewPublication> publications) {
        InitializeComponent();

        Datum = datum;

        Subscribers = subscribers;
        Publications = publications;
        SelectedSubscriber = subscribers.FirstOrDefault(s => s.Id == datum.SubscriberId);
        SelectedPublication = publications.FirstOrDefault(p => p.PubIndex == datum.PubIndex);
        DpkStartDate.SelectedDate = datum.StartDate.ToDateTime(TimeOnly.MinValue);
        // При ошибке ввода не возвращать прежнюю дату
        DpkStartDate.DateValidationError += (sender, e) =>
            DpkStartDate.SelectedDate = null;
        DurationText = $"{datum.Duration}";
        CopiesText = $"{datum.Copies}";

        DataContext = this;

        // фокус ввода на первое поле
        CbxSubscriber.Focus();
    } // SubscriptionWindow


    // Собрать данные из полей ввода и закрыть окно
    private void BtnOk_Click(object sender, RoutedEventArgs e) {
        e.Handled = true;

        if (SelectedSubscriber == null) {
            ShowError("Выберите клиента.");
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
            SelectedSubscriber.Id, SelectedPublication.PubIndex,
            DateOnly.FromDateTime(startDate), duration, copies
        );

        DialogResult = true;
        Close();
    } // BtnOk_Click


    // Ошибка формата ввода
    private void ShowError(string message) =>
        MessageUtils.ShowError(this, message);
} // class SubscriptionWindow
