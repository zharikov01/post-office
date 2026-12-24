using System.Globalization;
using System.Windows;
using DbEntitiesContext.Models;
using PostOfficeWpf.Infrastructure;
using PostOfficeWpf.Models;

namespace PostOfficeWpf.Views;

/// <summary>
/// Логика взаимодействия для PublicationWindow.xaml
/// Окно ввода сведений о новом издании. Окно проверяет цену с точностью до копеек.
/// Уникальность индекса и положительную цену проверяет процедура AddPublication
/// </summary>
public partial class PublicationWindow : Window
{
    // введенные данные - забирает модель представления после ShowDialog()
    public PublicationDatum Datum { get; set; }

    public List<PublicationType> PubTypes { get; set; }
    public PublicationType? SelectedPubType { get; set; }

    public string PubIndex { get; set; }
    public string PubTitle { get; set; }
    public string PriceText { get; set; }

    public PublicationWindow(PublicationDatum datum, List<PublicationType> pubTypes) {
        InitializeComponent();

        Datum = datum;

        PubTypes = pubTypes;
        SelectedPubType = pubTypes.FirstOrDefault(t => t.Name == datum.PubType);
        PubIndex = datum.PubIndex;
        PubTitle = datum.Title;
        PriceText = $"{datum.Price:f2}";

        DataContext = this;

        // фокус ввода на индекс издания
        TbxPubIndex.Focus();
    } // PublicationWindow


    // Собрать данные из полей ввода и закрыть окно
    private void BtnOk_Click(object sender, RoutedEventArgs e) {
        e.Handled = true;

        if (SelectedPubType == null) {
            ShowError("Выберите вид издания.");
            return;
        } // if

        // в цене допускаем и точку, и запятую
        bool isOk = double.TryParse(PriceText.Replace(".", ","),
            CultureInfo.DefaultThreadCurrentCulture, out double price);
        if (!isOk || price <= 0 || Math.Round(price, 2) != price) {
            ShowError("Введите цену в рублях и копейках.");
            return;
        } // if

        // получить значения полей ввода, поместить их в свойство окна
        Datum = new(SelectedPubType.Name, PubIndex, PubTitle, price);

        DialogResult = true;
        Close();
    } // BtnOk_Click


    // Ошибка формата ввода
    private void ShowError(string message) =>
        MessageUtils.ShowError(this, message);
} // class PublicationWindow
