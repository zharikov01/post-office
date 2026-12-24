using System.Windows;
using PostOfficeWpf.Infrastructure;

namespace PostOfficeWpf.Views;

/// <summary>
/// Логика взаимодействия для LoginWindow.xaml
/// Окно входа: логин и пароль.
/// Окно проверяет только, что поля заполнены; логин и пароль проверяет
/// PostController.Login - пароль хешируется и сравнивается с хешем в базе
/// </summary>
public partial class LoginWindow : Window
{
    // введенные логин и пароль
    private string _login;
    private string _password = "";

    public LoginWindow(string login) {
        InitializeComponent();

        // после неверного пароля логин подставляется снова, пароль - нет
        _login = login;
        TbxLogin.Text = login;

        // фокус ввода: логин пустой - на логин, иначе - на пароль
        if (login == "") {
            TbxLogin.Focus();
        } else {
            PbxPassword.Focus();
        } // if
    } // LoginWindow


    private void BtnOk_Click(object sender, RoutedEventArgs e) {
        e.Handled = true;

        if (string.IsNullOrWhiteSpace(TbxLogin.Text) || PbxPassword.Password == "") {
            MessageUtils.ShowError(this, "Введите логин и пароль.");
            return;
        } // if

        _login = TbxLogin.Text;
        _password = PbxPassword.Password;

        DialogResult = true;
        Close();
    } // BtnOk_Click


    public string GetLogin() => _login;
    public string GetPassword() => _password;
} // class LoginWindow
