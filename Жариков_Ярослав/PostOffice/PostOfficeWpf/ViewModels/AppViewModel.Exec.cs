using System.Windows.Input;
using DbEntitiesContext.Infrastructure;
using DbEntitiesContext.Models;
using DbEntitiesContext.Models.Dto;
using Microsoft.Win32;
using PostOfficeWpf.Documents;
using PostOfficeWpf.Infrastructure;
using PostOfficeWpf.Models;
using PostOfficeWpf.Views;
using QuestPDF.Fluent;

namespace PostOfficeWpf.ViewModels;

// Исполнители команд
public partial class AppViewModel
{
    // Каталог изданий
    private void CatalogExec(object o) {
        try {
            Publications.Clear();
            foreach (var publication in _queriesController.PublicationsGetAll()) {
                Publications.Add(publication);
            } // foreach publication

            TbcSelectedIndex = 0;
            Status = $"Каталог изданий: {Publications.Count}";
        }
        catch (Exception ex) {
            ShowError(ex);
        } // try-catch
    } // CatalogExec


    // Вход: окно с логином и паролем, проверка - PostController.Login
    // (пароль хешируется и сравнивается с хешем в базе). При неверном логине
    // или пароле окно открывается снова, логин подставляется
    private void LoginExec(object o) {
        string login = "";

        while (true) {
            var loginWindow = new LoginWindow(login);
            if (loginWindow.ShowDialog() != true) {
                return;
            } // if

            login = loginWindow.GetLogin();
            try {
                var user = _postController.Login(login, loginWindow.GetPassword());
                if (user != null) {
                    SetUser(user);
                    return;
                } // if

                MessageUtils.ShowError(HostWindow, "Неверный логин или пароль.");
            }
            catch (Exception ex) {
                ShowError(ex);
                return;
            } // try-catch
        } // while
    } // LoginExec


    // Текущий пользователь: роль - из учетной записи (у каждого пользователя одна роль),
    // работник и подписчик - для "Моего участка" и "Моих подписок"
    private void SetUser(User user) {
        var roleId = _postController.GetRoleId(user);
        if (roleId < RoleIds.Manager || roleId > RoleIds.Subscriber) {
            LogoutExec(null!);
            MessageUtils.ShowError(HostWindow, "Неизвестная роль пользователя.");
            return;
        } // if

        SetRole(roleId);

        _employeeId = null;
        if (user.Person.Employee != null && user.Person.Employee.IsWorking) {
            _employeeId = user.Person.Employee.Id;
        } // if

        _subscriberId = null;
        if (user.Person.Subscriber != null) {
            _subscriberId = user.Person.Subscriber.Id;
        } // if

        // данные прежнего пользователя не показываем
        MySubscriptions.Clear();
        MyHouses.Clear();
        ClearReceipt();
        ClearManager();

        var roleName = _postController.GetRolesAll().First(role => role.Id == (int)_roleId).Name;
        if (_roleId != RoleIds.Subscriber && _subscriberId != null) {
            roleName += ", подписчик";
        } // if

        ShowUser($"{user.Person.ShortName} ({user.Login}) - {roleName}");
        CatalogExec(null!);
    } // SetUser


    // Выход: снова гость
    private void LogoutExec(object o) {
        SetRole(RoleIds.Guest);
        _employeeId = null;
        _subscriberId = null;

        MySubscriptions.Clear();
        MyHouses.Clear();
        ClearReceipt();
        ClearManager();

        ShowUser("Гость");
        CatalogExec(o);
    } // LogoutExec


    // Мои подписки: вся история подписки. Доступны любой роли: если человек
    // не подписчик (например, уволенный почтальон без подписок), список пустой
    private void MySubscriptionsExec(object o) {
        try {
            MySubscriptions.Clear();
            if (_subscriberId != null) {
                foreach (var subscription in _queriesController.SubscriptionsBySubscriber((int)_subscriberId)) {
                    MySubscriptions.Add(subscription);
                } // foreach subscription
            } // if

            TbcSelectedIndex = 1;
            Status = $"Мои подписки: {MySubscriptions.Count}";
        }
        catch (Exception ex) {
            ShowError(ex);
        } // try-catch
    } // MySubscriptionsExec


    // Мой участок: дома, которые обслуживает почтальон
    private void MyDistrictExec(object o) {
        try {
            MyHouses.Clear();
            foreach (var house in _queriesController.HousesByPostman((int)_employeeId!)) {
                MyHouses.Add(house);
            } // foreach house

            TbcSelectedIndex = 2;
            Status = $"Мой участок: домов {MyHouses.Count}";
        }
        catch (Exception ex) {
            ShowError(ex);
        } // try-catch
    } // MyDistrictExec


    #region Оператор

    // Регистрация клиента отдельно от оформления подписки.
    private void RegisterSubscriberExec(object o) {
        List<Street> streets;
        List<House> houses;
        try {
            streets = _postController.GetStreetsAll();
            houses = _postController.GetHousesAll();
        }
        catch (Exception ex) {
            ShowError(ex);
            return;
        } // try-catch

        SubscriberDatum datum = new("", "", "", "", "", "", "", "", 0);
        while (true) {
            var clientWindow = new ClientWindow(datum, streets, houses);
            if (clientWindow.ShowDialog() != true) {
                return;
            } // if

            datum = clientWindow.Datum;
            try {
                _queriesController.RegisterSubscriber(
                    datum.Surname, datum.Name, datum.Patronymic, datum.Passport,
                    datum.Login, datum.Password, datum.Street, datum.Building, datum.Flat
                );

                Status = $"Зарегистрирован клиент {datum.Surname} {datum.Name}.";
                return;
            }
            catch (Exception ex) {
                ShowError(ex);
            } // try-catch
        } // while
    } // RegisterSubscriberExec


    // Оформление подписки: окно ввода, процедура CreateSubscription, выданная квитанция.
    // Если процедура отклонила оформление (например, подписка задним числом),
    // окно открывается снова с введенными данными -
    // их не нужно набирать заново
    private void CreateSubscriptionExec(object o) {
        // списки окна: зарегистрированные клиенты и каталог изданий
        List<SubscriptionClient> subscribers;
        List<ViewPublication> publications;
        try {
            subscribers = _queriesController.SubscriptionClientsGetAll();
            publications = _queriesController.PublicationsGetAll();
        }
        catch (Exception ex) {
            ShowError(ex);
            return;
        } // try-catch

        // пустые поля; подписка с 1-го числа следующего месяца на 12 месяцев, 1 экз.
        SubscriptionDatum datum = new(0, "", FirstDayOfNextMonth(), 12, 1);

        while (true) {
            var subscriptionWindow = new SubscriptionWindow(datum, subscribers, publications);
            if (subscriptionWindow.ShowDialog() != true) {
                return;
            } // if

            datum = subscriptionWindow.Datum;
            try {
                var receipt = _queriesController.CreateSubscription(
                    datum.SubscriberId, datum.PubIndex, datum.StartDate, datum.Duration, datum.Copies
                );

                ShowReceipt(receipt);
                ShowMessages();
                return;
            }
            catch (Exception ex) {
                ShowError(ex);
            } // try-catch
        } // while
    } // CreateSubscriptionExec


    // Добавление издания в квитанцию, выданную сегодня: окно ввода,
    // процедура AddPublicationToReceipt, квитанция с новой общей стоимостью.
    // При отказе процедуры окно открывается снова с введенными данными
    private void AddToReceiptExec(object o) {
        List<ViewPublication> publications;
        List<string> receiptNumbers;
        try {
            receiptNumbers = _postController.GetReceiptNumbers(todayOnly: true);
            publications = _queriesController.PublicationsGetAll();
        }
        catch (Exception ex) {
            ShowError(ex);
            return;
        } // try-catch

        // номер последней показанной квитанции, если она выдана сегодня
        string receiptNumber = receiptNumbers.Contains(_receiptNumber) ? _receiptNumber : "";
        ReceiptAdditionDatum datum = new(receiptNumber, "", FirstDayOfNextMonth(), 12, 1);

        while (true) {
            var additionWindow = new ReceiptAdditionWindow(datum, publications, receiptNumbers);
            if (additionWindow.ShowDialog() != true) {
                return;
            } // if

            datum = additionWindow.Datum;
            try {
                // процедура дополняет квитанцию по Id, у оператора - номер
                // с квитанции клиента: Id находим по номеру
                var found = _queriesController.ReceiptByNumber(datum.ReceiptNumber);

                var receipt = _queriesController.AddPublicationToReceipt(
                    found.Id, datum.PubIndex, datum.StartDate, datum.Duration, datum.Copies
                );

                ShowReceipt(receipt);
                ShowMessages();
                return;
            }
            catch (Exception ex) {
                ShowError(ex);
            } // try-catch
        } // while
    } // AddToReceiptExec


    // Поиск квитанции по номеру, выданному клиенту
    private void FindReceiptExec(object o) {
        try {
            var numberWindow = new ReceiptNumberWindow(_receiptNumber, _postController.GetReceiptNumbers());
            if (numberWindow.ShowDialog() != true) {
                return;
            } // if

            ShowReceipt(_queriesController.ReceiptByNumber(numberWindow.GetNumber()));
        }
        catch (Exception ex) {
            // После неудачного поиска не выдаём прежнюю квитанцию за найденную.
            ClearReceipt();
            Status = "Ошибка поиска квитанции.";
            ShowError(ex);
        } // try-catch
    } // FindReceiptExec


    // Сохранение открытой квитанции в PDF: без повторного запроса к базе.
    private void SaveReceiptExec(object o) {
        var receipt = _receiptForSave;
        if (!IsOperator || receipt == null) {
            return;
        } // if

        try {
            SaveFileDialog dialog = new() {
                Title = $"Сохранить квитанцию {receipt.Number}",
                FileName = $"Квитанция_{receipt.Number}.pdf",
                Filter = "Документы PDF (*.pdf)|*.pdf",
                DefaultExt = ".pdf"
            };

            if (dialog.ShowDialog(HostWindow) == true) {
                new ReceiptPdfDocument(receipt).GeneratePdf(dialog.FileName);
                Status = $"Квитанция {receipt.Number} сохранена в PDF.";
            } // if
        }
        catch (Exception ex) {
            ShowError(ex);
        } // try-catch
    } // SaveReceiptExec


    // Новое издание в каталог: окно ввода, процедура AddPublication,
    // обновленный каталог. При отказе процедуры окно открывается снова
    private void AddPublicationExec(object o) {
        List<PublicationType> pubTypes;
        try {
            pubTypes = _postController.GetPublicationTypesAll();
        }
        catch (Exception ex) {
            ShowError(ex);
            return;
        } // try-catch

        PublicationDatum datum = new("", "", "", 0);

        while (true) {
            var publicationWindow = new PublicationWindow(datum, pubTypes);
            if (publicationWindow.ShowDialog() != true) {
                return;
            } // if

            datum = publicationWindow.Datum;
            try {
                var added = _queriesController.AddPublication(
                    datum.PubType, datum.PubIndex, datum.Title, datum.Price
                );

                // каталог с новым изданием
                CatalogExec(o);
                Status =
                    $"Добавлено издание {added.PubIndex} \"{added.Title}\", {added.Price:n2} руб.; " +
                    $"изданий в каталоге: {Publications.Count}";

                ShowMessages();
                return;
            }
            catch (Exception ex) {
                ShowError(ex);
            } // try-catch
        } // while
    } // AddPublicationExec


    // Вывод квитанции на вкладку "Квитанция": шапка и строки
    private void ShowReceipt(ReceiptDocument receipt) {
        _receiptNumber = receipt.Number;

        ReceiptText = $"""
            Квитанция {receipt.Number} от {receipt.IssueDate:dd.MM.yyyy}
            Подписчик: {receipt.Subscriber}
            Адрес: {receipt.Address}
            Общая стоимость подписки: {receipt.TotalCost:n2} руб.
            """;

        ReceiptLines.Clear();
        foreach (var line in receipt.Lines) {
            ReceiptLines.Add(line);
        } // foreach line

        TbcSelectedIndex = 3;
        Status =
            $"Квитанция {receipt.Number}: изданий {ReceiptLines.Count}, итог {receipt.TotalCost:n2} руб.";

        SetReceiptForSave(receipt);
    } // ShowReceipt


    private void SetReceiptForSave(ReceiptDocument? receipt) {
        _receiptForSave = receipt;
        CommandManager.InvalidateRequerySuggested();
    } // SetReceiptForSave


    // Квитанция прежнего пользователя не показывается
    private void ClearReceipt() {
        SetReceiptForSave(null);
        _receiptNumber = "";
        ReceiptLines.Clear();
        ReceiptText = "Квитанция не выбрана";
    } // ClearReceipt


    // Сообщения хранимых процедур (print)
    private void ShowMessages() {
        MessageUtils.ShowMessages(HostWindow, _queriesController.Messages);
    } // ShowMessages


    // Первое число следующего месяца: подписка начинается с 1-го числа
    // и не раньше дня оформления
    private DateOnly FirstDayOfNextMonth() {
        var today = DateOnly.FromDateTime(DateTime.Now);
        return new DateOnly(today.Year, today.Month, 1).AddMonths(1);
    } // FirstDayOfNextMonth

    #endregion


    #region Заведующий

    // Прием почтальона: выбор человека из People (людей заводит оператор),
    // процедура HirePostman, участки после приема.
    // При отказе процедуры (дата в будущем или раньше прошлого увольнения)
    // окно открывается снова с выбранными данными
    private void HirePostmanExec(object o) {
        // кандидаты: люди, которые сейчас не работают
        List<Person> candidates;
        try {
            candidates = _postController.GetHireCandidates();
        }
        catch (Exception ex) {
            ShowError(ex);
            return;
        } // try-catch

        // человек не выбран, дата приема - сегодня
        HireDatum datum = new(0, DateOnly.FromDateTime(DateTime.Now));

        while (true) {
            var hireWindow = new HireWindow(datum, candidates);
            if (hireWindow.ShowDialog() != true) {
                return;
            } // if

            datum = hireWindow.Datum;
            try {
                _queriesController.HirePostman(datum.PersonId, datum.HireDate);

                // "Почтальон принят на работу, участок N передан от почтальона ..."
                DistrictsExec(o);
                ShowMessages();
                return;
            }
            catch (Exception ex) {
                ShowError(ex);
            } // try-catch
        } // while
    } // HirePostmanExec


    // Увольнение почтальона: выбор из работающих почтальонов, процедура FirePostman,
    // участки после увольнения. Если участки некому передать, процедура откажет
    private void FirePostmanExec(object o) {
        List<PostmanDatum> postmen;
        try {
            var districts = _queriesController.DistrictsGetAll();
            postmen = _queriesController.EmployeesGetAll()
                .Where(employee => employee.RoleId == (int)RoleIds.Postman && employee.FireDate == null)
                .Select(postman => new PostmanDatum(
                    postman,
                    districts.Where(district => district.PostmanId == postman.Id)
                        .Select(district => district.Number).ToList()))
                .ToList();
        }
        catch (Exception ex) {
            ShowError(ex);
            return;
        } // try-catch

        var fireWindow = new FireWindow(postmen);
        if (fireWindow.ShowDialog() != true) {
            return;
        } // if

        try {
            _queriesController.FirePostman(fireWindow.GetPostman().Id);

            // "Почтальон уволен, участки переданы"
            DistrictsExec(o);
            ShowMessages();
        }
        catch (Exception ex) {
            ShowError(ex);
        } // try-catch
    } // FirePostmanExec


    // Участки и почтальоны, которые их обслуживают
    private void DistrictsExec(object o) {
        try {
            Districts.Clear();
            foreach (var district in _queriesController.DistrictsGetAll()) {
                Districts.Add(district);
            } // foreach district

            TbcSelectedIndex = 4;
            Status = $"Участков: {Districts.Count}";
        }
        catch (Exception ex) {
            ShowError(ex);
        } // try-catch
    } // DistrictsExec


    // Запрос 1. Наименование и количество экземпляров всех изданий,
    // получаемых отделением связи
    private void Query01Exec(object o) {
        try {
            Query01.Clear();
            foreach (var publication in _queriesController.PublicationsCopies()) {
                Query01.Add(publication);
            } // foreach publication

            ShowQuery(0, $"Запрос 1: изданий {Query01.Count}");
        }
        catch (Exception ex) {
            ShowError(ex);
        } // try-catch
    } // Query01Exec


    // Запрос 2. По заданному адресу определить фамилию почтальона,
    // обслуживающего подписчика
    private void Query02Exec(object o) {
        try {
            var addressWindow = new AddressWindow(
                _query02Datum, _postController.GetStreetsAll(), _postController.GetHousesAll()
            );
            if (addressWindow.ShowDialog() != true) {
                return;
            } // if

            _query02Datum = addressWindow.Datum;

            Query02.Clear();
            foreach (var postman in _queriesController.PostmanByAddress(
                         _query02Datum.Street, _query02Datum.Building)) {
                Query02.Add(postman);
            } // foreach postman

            Query02Caption =
                $"Почтальон, обслуживающий адрес: {_query02Datum.Street}, д. {_query02Datum.Building}";
            ShowQuery(1, $"Запрос 2: найдено {Query02.Count}");
        }
        catch (Exception ex) {
            ShowError(ex);
        } // try-catch
    } // Query02Exec


    // Запрос 3. Какие газеты выписывает гражданин с указанной фамилией, именем, отчеством
    private void Query03Exec(object o) {
        try {
            // Полные тезки дают один пункт, паспорт и адрес остаются в выдаче.
            var people = _queriesController.SubscribersGetAll()
                .Select(subscriber => new PersonDatum(
                    subscriber.SubscriberSurname, subscriber.SubscriberName, subscriber.SubscriberPatronymic))
                .Distinct()
                .OrderBy(person => person.FullName)
                .ToList();

            if (people.Count == 0) {
                MessageUtils.ShowInfo(HostWindow, "В списке нет подписчиков.", "Запрос 3");
                return;
            } // if

            var personWindow = new PersonWindow(_query03Datum, people);
            if (personWindow.ShowDialog() != true) {
                return;
            } // if

            _query03Datum = personWindow.Datum;
            Query03.Clear();
            foreach (var newspaper in _queriesController.NewspapersBySubscriber(
                         _query03Datum.Surname, _query03Datum.Name, _query03Datum.Patronymic)) {
                Query03.Add(newspaper);
            } // foreach newspaper

            Query03Caption =
                $"Газеты, которые выписывает {_query03Datum.FullName}";
            ShowQuery(2, $"Запрос 3: газет {Query03.Count}");
        }
        catch (Exception ex) {
            ShowError(ex);
        } // try-catch
    } // Query03Exec


    // Запрос 4. Сколько почтальонов работает в почтовом отделении
    private void Query04Exec(object o) {
        try {
            var count = _queriesController.WorkingPostmenCount();

            Query04Result = $"В почтовом отделении работает почтальонов: {count}";
            ShowQuery(3, $"Запрос 4: почтальонов {count}");
        }
        catch (Exception ex) {
            ShowError(ex);
        } // try-catch
    } // Query04Exec


    // Запрос 5. На каком участке количество экземпляров подписных изданий максимально
    // (при равенстве - все участки с максимумом)
    private void Query05Exec(object o) {
        try {
            Query05.Clear();
            foreach (var district in _queriesController.DistrictWithMaxCopies()) {
                Query05.Add(district);
            } // foreach district

            ShowQuery(4, $"Запрос 5: участков {Query05.Count}");
        }
        catch (Exception ex) {
            ShowError(ex);
        } // try-catch
    } // Query05Exec


    // Запрос 6. Каков средний срок подписки по каждому изданию
    private void Query06Exec(object o) {
        try {
            Query06.Clear();
            foreach (var publication in _queriesController.AvgDurationByPublication()) {
                Query06.Add(publication);
            } // foreach publication

            ShowQuery(5, $"Запрос 6: изданий {Query06.Count}");
        }
        catch (Exception ex) {
            ShowError(ex);
        } // try-catch
    } // Query06Exec


    // Справка о количестве подписчиков, газет и журналов, выписанных
    // на текущий момент (по подпискам, оформленным в текущем году) - на форме
    private void InquiryExec(object o) {
        try {
            InquiryData = _queriesController.SubscriptionsInquiry();
            InquiryText = $"Справка по подпискам, оформленным в {DateTime.Now.Year} году";
            ShowQuery(6, "Справка сформирована");
        }
        catch (Exception ex) {
            InquiryData = null;
            InquiryText = "Не удалось обновить справку.";
            Status = InquiryText;
            ShowError(ex);
        } // try-catch
    } // InquiryExec


    // Отчет о доставке почтой газет и журналов, упорядочен по участкам
    private void ReportExec(object o) {
        try {
            var report = _queriesController.DeliveryReport();

            ReportLines.Clear();
            foreach (var line in report.Lines) {
                ReportLines.Add(line);
            } // foreach line

            ReportPublicationTotals.Clear();
            foreach (var total in report.PublicationTotals) {
                ReportPublicationTotals.Add(total);
            } // foreach total

            ReportDistrictTotals.Clear();
            foreach (var total in report.DistrictTotals) {
                ReportDistrictTotals.Add(total);
            } // foreach total

            var reportDate = DateOnly.FromDateTime(DateTime.Now);
            ReportText =
                $"Отчет о доставке на {reportDate:dd.MM.yyyy}. Работает почтальонов: {report.TotalPostmen}, " +
                $"участков: {report.TotalDistricts}, различных изданий: {report.TotalPublications}";

            TbcSelectedIndex = 6;
            Status = $"Отчет о доставке: строк {ReportLines.Count}";
            SetReportForSave((reportDate, report));
        }
        catch (Exception ex) {
            SetReportForSave(null);
            ReportLines.Clear();
            ReportPublicationTotals.Clear();
            ReportDistrictTotals.Clear();
            ReportText = "Не удалось обновить отчет.";
            Status = ReportText;
            ShowError(ex);
        } // try-catch
    } // ReportExec


    // Сохранение открытого отчета в PDF: без повторного запроса к базе.
    private void SaveReportExec(object o) {
        var snapshot = _reportForSave;
        if (!IsManager || snapshot == null) {
            return;
        } // if

        var (reportDate, report) = snapshot.Value;
        try {
            SaveFileDialog dialog = new() {
                Title = $"Сохранить отчет о доставке на {reportDate:dd.MM.yyyy}",
                FileName = $"Отчет_о_доставке_{reportDate:yyyy-MM-dd}.pdf",
                Filter = "Документы PDF (*.pdf)|*.pdf",
                DefaultExt = ".pdf"
            };

            if (dialog.ShowDialog(HostWindow) == true) {
                new DeliveryReportPdfDocument(reportDate, report).GeneratePdf(dialog.FileName);
                Status = $"Отчет о доставке на {reportDate:dd.MM.yyyy} сохранен в PDF.";
            } // if
        }
        catch (Exception ex) {
            ShowError(ex);
        } // try-catch
    } // SaveReportExec


    private void SetReportForSave((DateOnly Date, Report Data)? snapshot) {
        _reportForSave = snapshot;
        CommandManager.InvalidateRequerySuggested();
    } // SetReportForSave


    // Вкладка запроса: вкладка "Запросы", на ней - вкладка с номером index
    private void ShowQuery(int index, string status) {
        TbcSelectedIndex = 5;
        QueryIndex = index;
        Status = status;
    } // ShowQuery


    // Данные заведующего не показываются следующему пользователю
    private void ClearManager() {
        SetReportForSave(null);
        Districts.Clear();
        Query01.Clear();
        Query02.Clear();
        Query03.Clear();
        Query05.Clear();
        Query06.Clear();
        ReportLines.Clear();
        ReportPublicationTotals.Clear();
        ReportDistrictTotals.Clear();

        Query04Result = "Сколько почтальонов работает в почтовом отделении";
        InquiryData = null;
        InquiryText = "Количество подписчиков, газет и журналов, выписанных на текущий момент";
        ReportText = "Отчет не сформирован";
    } // ClearManager

    #endregion


    // Ошибка команды: процедуры базы сообщают об ошибках исключением,
    // показываем первое сообщение сервера
    private void ShowError(Exception ex) {
        MessageUtils.ShowError(HostWindow, Utils.ErrorMessage(ex));
    } // ShowError


    // Текущий пользователь - в строке состояния
    private void ShowUser(string user) => UserText = user;
} // class AppViewModel
