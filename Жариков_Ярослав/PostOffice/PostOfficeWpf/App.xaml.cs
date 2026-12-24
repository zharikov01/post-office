using System.Globalization;
using System.Windows;

namespace PostOfficeWpf;

/// <summary>
/// Interaction logic for App.xaml
/// </summary>
public partial class App : Application
{
    // Культура задаётся здесь, а на окнах стоит Language="ru-RU":
    // привязки берут культуру из Language элемента, а интерполяция строк
    // в коде - из культуры потока
    protected override void OnStartup(StartupEventArgs e) {
        // культура задаётся ДО базового метода: он запускает переход
        // на стартовое окно, и к этому моменту она уже должна действовать
        CultureInfo.DefaultThreadCurrentCulture = new CultureInfo("ru-RU");
        CultureInfo.DefaultThreadCurrentUICulture = new CultureInfo("ru-RU");

        QuestPDF.Settings.License = QuestPDF.Infrastructure.LicenseType.Community;

        base.OnStartup(e);
    } // OnStartup
} // class App
