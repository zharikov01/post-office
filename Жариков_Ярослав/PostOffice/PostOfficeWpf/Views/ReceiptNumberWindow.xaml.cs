using System.Windows;
using PostOfficeWpf.Infrastructure;

namespace PostOfficeWpf.Views;

/// <summary>
/// Логика взаимодействия для ReceiptNumberWindow.xaml
/// Окно выбора или ввода номера квитанции
/// </summary>
public partial class ReceiptNumberWindow : Window
{
    // номер квитанции
    public string ReceiptNumber { get; set; }

    public List<string> ReceiptNumbers { get; set; }

    public ReceiptNumberWindow(string number, List<string> receiptNumbers) {
        InitializeComponent();

        ReceiptNumbers = receiptNumbers;
        ReceiptNumber = number;
        DataContext = this;

        // фокус ввода на поле ввода
        CbxNumber.Focus();
    } // ReceiptNumberWindow


    private void BtnOk_Click(object sender, RoutedEventArgs e) {
        e.Handled = true;

        if (string.IsNullOrWhiteSpace(ReceiptNumber)) {
            MessageUtils.ShowError(this, "Введите номер квитанции.");
            return;
        } // if

        DialogResult = true;
        Close();
    } // BtnOk_Click


    public string GetNumber() => ReceiptNumber;
} // class ReceiptNumberWindow
