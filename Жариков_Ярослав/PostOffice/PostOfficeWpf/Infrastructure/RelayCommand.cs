using System.Windows.Input;

namespace PostOfficeWpf.Infrastructure;

// Первичный конструктор ожидает два параметра
// 1) execute    - выполняемое действие
// 2) canExecute - признак, можно ли исполнять команду (по умолчанию null - всегда можно)
public class RelayCommand(Action<object> execute, Func<object, bool> canExecute = null!)
    : ICommand
{
    // событие, зажигаемое при изменении условия допустимости выполнения команды
    public event EventHandler? CanExecuteChanged {
        add => CommandManager.RequerySuggested += value;
        remove => CommandManager.RequerySuggested -= value;
    } // CanExecuteChanged

    // определяет, может ли команда выполняться
    public bool CanExecute(object? parameter) => canExecute == null! || canExecute(parameter!);

    // собственно выполняет логику команды
    public void Execute(object? parameter) => execute(parameter!);
} // class RelayCommand
