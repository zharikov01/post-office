using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Input;
using DbEntitiesContext.Controllers;
using DbEntitiesContext.Infrastructure;
using DbEntitiesContext.Models.Dto;
using PostOfficeWpf.Infrastructure;
using PostOfficeWpf.Models;
using PostOfficeWpf.Views;

namespace PostOfficeWpf.ViewModels;

// Компонент ViewModel паттерна MVVM.
// Один интерфейс для всех ролей: команды, не положенные текущей роли,
// выключены (условие CanExecute команды)
public partial class AppViewModel : INotifyPropertyChanged
{
    public MainWindow HostWindow { get; set; }

    // контроллеры работы с базой данных: ADO.NET и EF Core
    private QueriesController _queriesController;
    private PostController _postController;


    #region Текущий пользователь
    // при запуске приложение работает с гостем

    // роль: Guest - гость, иначе одна из ролей пользователя
    private RoleIds _roleId = RoleIds.Guest;

    // работник (заведующий, оператор, почтальон), null - не работник
    private int? _employeeId;

    // подписчик, null - не подписчик; работник тоже может быть подписчиком
    private int? _subscriberId;

    public bool IsSignedIn => IsManager || IsOperator || IsPostman || _roleId == RoleIds.Subscriber;
    public bool IsPostman => _roleId == RoleIds.Postman;
    public bool IsOperator => _roleId == RoleIds.Operator;
    public bool IsManager => _roleId == RoleIds.Manager;

    private void SetRole(RoleIds roleId) {
        TbcSelectedIndex = 0;
        _roleId = roleId;

        OnPropertyChanged(nameof(IsSignedIn));
        OnPropertyChanged(nameof(IsPostman));
        OnPropertyChanged(nameof(IsOperator));
        OnPropertyChanged(nameof(IsManager));
        CommandManager.InvalidateRequerySuggested();
    } // SetRole
    #endregion


    #region Реализация INotifyPropertyChanged
    public event PropertyChangedEventHandler? PropertyChanged;

    protected virtual void OnPropertyChanged([CallerMemberName] string? propertyName = null) {
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
    }

    protected bool SetField<T>(ref T field, T value, [CallerMemberName] string? propertyName = null) {
        if (EqualityComparer<T>.Default.Equals(field, value)) return false;
        field = value;
        OnPropertyChanged(propertyName);
        return true;
    }
    #endregion


    #region Текст и выбранные вкладки главного окна
    private string _status = "";
    public string Status {
        get => _status;
        set => SetField(ref _status, value, nameof(Status));
    }

    private string _userText = "";
    public string UserText {
        get => _userText;
        set => SetField(ref _userText, value, nameof(UserText));
    }

    private string _receiptText = "Квитанция не выбрана";
    public string ReceiptText {
        get => _receiptText;
        set => SetField(ref _receiptText, value, nameof(ReceiptText));
    }

    private string _query02Caption = "Почтальон, обслуживающий подписчика по заданному адресу";
    public string Query02Caption {
        get => _query02Caption;
        set => SetField(ref _query02Caption, value, nameof(Query02Caption));
    }

    private string _query03Caption = "Газеты, которые выписывает гражданин с указанной фамилией, именем, отчеством";
    public string Query03Caption {
        get => _query03Caption;
        set => SetField(ref _query03Caption, value, nameof(Query03Caption));
    }

    private string _query04Result = "Сколько почтальонов работает в почтовом отделении";
    public string Query04Result {
        get => _query04Result;
        set => SetField(ref _query04Result, value, nameof(Query04Result));
    }

    private string _inquiryText = "Количество подписчиков, газет и журналов, выписанных на текущий момент";
    public string InquiryText {
        get => _inquiryText;
        set => SetField(ref _inquiryText, value, nameof(InquiryText));
    }

    private Inquiry? _inquiryData;
    public Inquiry? InquiryData {
        get => _inquiryData;
        set => SetField(ref _inquiryData, value, nameof(InquiryData));
    }

    private string _reportText = "Отчет не сформирован";
    public string ReportText {
        get => _reportText;
        set => SetField(ref _reportText, value, nameof(ReportText));
    }

    private int _tbcSelectedIndex;
    public int TbcSelectedIndex {
        get => _tbcSelectedIndex;
        set => SetField(ref _tbcSelectedIndex, value, nameof(TbcSelectedIndex));
    }

    private int _queryIndex;
    public int QueryIndex {
        get => _queryIndex;
        set => SetField(ref _queryIndex, value, nameof(QueryIndex));
    }
    #endregion


    #region Коллекции для отображения
    // каталог изданий - его видят все, в том числе гость
    public ObservableCollection<ViewPublication> Publications { get; set; } = [];

    // мои подписки - вся история подписки
    public ObservableCollection<ViewSubscription> MySubscriptions { get; set; } = [];

    // мой участок - дома почтальона
    public ObservableCollection<ViewHouse> MyHouses { get; set; } = [];

    // строки квитанции: что выписано и на какой срок
    public ObservableCollection<ReceiptLine> ReceiptLines { get; set; } = [];

    // заведующий: участки и почтальоны
    public ObservableCollection<ViewDistrict> Districts { get; set; } = [];

    // заведующий: результаты запросов 1, 2, 3, 5, 6
    // (запрос 4 - одно значение, справка - три показателя, выводятся текстом)
    public ObservableCollection<PublicationCopies> Query01 { get; set; } = [];
    public ObservableCollection<PostmanAtAddress> Query02 { get; set; } = [];
    public ObservableCollection<SubscriberNewspaper> Query03 { get; set; } = [];
    public ObservableCollection<DistrictCopies> Query05 { get; set; } = [];
    public ObservableCollection<PublicationAvgDuration> Query06 { get; set; } = [];

    // заведующий: отчет о доставке - три таблицы, итоги по отделению - текстом
    public ObservableCollection<ReportLine> ReportLines { get; set; } = [];
    public ObservableCollection<ReportPublicationTotal> ReportPublicationTotals { get; set; } = [];
    public ObservableCollection<ReportDistrictTotal> ReportDistrictTotals { get; set; } = [];
    #endregion


    // параметры последних запросов 2 и 3: подставляются при следующем вызове
    private AddressDatum _query02Datum = new("", "");
    private PersonDatum _query03Datum = new("", "", "");


    // номер последней показанной квитанции: подставляется в окна
    // добавления издания и поиска квитанции
    private string _receiptNumber = "";

    // Квитанция, доступная для сохранения в файл.
    private ReceiptDocument? _receiptForSave;

    // Отчет, доступный для сохранения в файл.
    private (DateOnly Date, Report Data)? _reportForSave;


    #region Команды
    // Файл
    public RelayCommand CatalogCommand { get; set; }
    public RelayCommand ExitCommand { get; set; }

    // О программе
    public RelayCommand AboutCommand { get; set; }

    // Вход и выход из учетной записи
    public RelayCommand LoginCommand { get; set; }
    public RelayCommand LogoutCommand { get; set; }

    // Подписчик и почтальон
    public RelayCommand MySubscriptionsCommand { get; set; }
    public RelayCommand MyDistrictCommand { get; set; }

    // Оператор
    public RelayCommand RegisterSubscriberCommand { get; set; }
    public RelayCommand CreateSubscriptionCommand { get; set; }
    public RelayCommand AddToReceiptCommand { get; set; }
    public RelayCommand FindReceiptCommand { get; set; }
    public RelayCommand SaveReceiptCommand { get; set; }
    public RelayCommand AddPublicationCommand { get; set; }

    // Заведующий
    public RelayCommand HirePostmanCommand { get; set; }
    public RelayCommand FirePostmanCommand { get; set; }
    public RelayCommand DistrictsCommand { get; set; }
    public RelayCommand Query01Command { get; set; }
    public RelayCommand Query02Command { get; set; }
    public RelayCommand Query03Command { get; set; }
    public RelayCommand Query04Command { get; set; }
    public RelayCommand Query05Command { get; set; }
    public RelayCommand Query06Command { get; set; }
    public RelayCommand InquiryCommand { get; set; }
    public RelayCommand ReportCommand { get; set; }
    public RelayCommand SaveReportCommand { get; set; }
    #endregion


    public AppViewModel(MainWindow hostWindow,
        QueriesController queriesController, PostController postController) {
        HostWindow = hostWindow;
        _queriesController = queriesController;
        _postController = postController;

        // Создание команд с передачей им обработчиков и условий выполнения.
        // Обработчики - в этом же классе, файл AppViewModel.Exec.cs
        CatalogCommand = new(CatalogExec);
        ExitCommand = new(o => Application.Current.Shutdown(0));

        // Показать окно сведений о программе
        AboutCommand = new(o => {
            var aboutWin = new AboutWindow { Owner = HostWindow };
            aboutWin.ShowDialog();
        });

        // вход - окно с логином и паролем; войти другим пользователем можно и без выхода
        LoginCommand = new(LoginExec);
        LogoutCommand = new(LogoutExec, o => IsSignedIn);

        // "Мои подписки" - любой роли: нет подписок - пустой список
        MySubscriptionsCommand = new(MySubscriptionsExec, o => IsSignedIn);
        MyDistrictCommand = new(MyDistrictExec, o => _roleId == RoleIds.Postman);

        RegisterSubscriberCommand = new(RegisterSubscriberExec, o => _roleId == RoleIds.Operator);
        CreateSubscriptionCommand = new(CreateSubscriptionExec, o => _roleId == RoleIds.Operator);
        AddToReceiptCommand = new(AddToReceiptExec, o => _roleId == RoleIds.Operator);
        FindReceiptCommand = new(FindReceiptExec, o => _roleId == RoleIds.Operator);
        SaveReceiptCommand = new(SaveReceiptExec, o => IsOperator && _receiptForSave != null);
        AddPublicationCommand = new(AddPublicationExec, o => _roleId == RoleIds.Operator);

        HirePostmanCommand = new(HirePostmanExec, o => _roleId == RoleIds.Manager);
        FirePostmanCommand = new(FirePostmanExec, o => _roleId == RoleIds.Manager);
        DistrictsCommand = new(DistrictsExec, o => _roleId == RoleIds.Manager);
        Query01Command = new(Query01Exec, o => _roleId == RoleIds.Manager);
        Query02Command = new(Query02Exec, o => _roleId == RoleIds.Manager);
        Query03Command = new(Query03Exec, o => _roleId == RoleIds.Manager);
        Query04Command = new(Query04Exec, o => _roleId == RoleIds.Manager);
        Query05Command = new(Query05Exec, o => _roleId == RoleIds.Manager);
        Query06Command = new(Query06Exec, o => _roleId == RoleIds.Manager);
        InquiryCommand = new(InquiryExec, o => _roleId == RoleIds.Manager);
        ReportCommand = new(ReportExec, o => _roleId == RoleIds.Manager);
        SaveReportCommand = new(SaveReportExec, o => IsManager && _reportForSave != null);

        // при запуске - гость, каталог изданий
        ShowUser("Гость");
        CatalogExec(null!);
    } // AppViewModel
} // class AppViewModel
