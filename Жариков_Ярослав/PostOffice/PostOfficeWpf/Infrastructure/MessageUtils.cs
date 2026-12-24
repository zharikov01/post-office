using System.Text;
using System.Windows;

namespace PostOfficeWpf.Infrastructure;

// Вспомогательные методы для вывода сообщений
public static class MessageUtils
{
    public static void ShowError(Window owner, string message) {
        MessageBox.Show(owner, message, "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
    } // ShowError


    public static void ShowInfo(Window owner, string message, string title = "Сведения") {
        MessageBox.Show(owner, message, title, MessageBoxButton.OK, MessageBoxImage.Information);
    } // ShowInfo


    public static void ShowMessages(Window owner, List<string> messages) {
        var sb = new StringBuilder();
        foreach (var message in messages) {
            sb.AppendLine(message);
        } // foreach message

        ShowInfo(owner, sb.ToString());
    } // ShowMessages
} // class MessageUtils
