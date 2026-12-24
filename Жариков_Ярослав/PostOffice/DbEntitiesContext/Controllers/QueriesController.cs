// Работа с базой данных средствами ADO.NET: хранимые процедуры,
// запросы к представлениям, функции базы данных.
// Пакет NuGet Microsoft.Data.SqlClient приходит вместе с EF Core

using System.Data;
using DbEntitiesContext.Context;
using DbEntitiesContext.Infrastructure;
using DbEntitiesContext.Models.Dto;
using Microsoft.Data.SqlClient;

namespace DbEntitiesContext.Controllers;

public class QueriesController
{
    // строка подключения: каждый метод открывает свое соединение
    // и закрывает его при выходе из метода (using)
    private readonly string _connectionString;

    // Сообщения print процедуры, изменяющей данные: "Почтальон принят на работу...",
    // "Подписка оформлена". Список очищается в начале такого вызова.
    // Ошибки процедур, ограничений и триггеров приходят исключением SqlException
    public List<string> Messages { get; } = [];


    // строка подключения
    public QueriesController(string connectionString) {
        _connectionString = connectionString;
    } // QueriesController


    // строка подключения - общая с контекстом EF Core
    public QueriesController() : this(PostContext.ConnectionString) {
    } // QueriesController


    #region Запросы по заданию

    // Запрос 1
    // Наименование и количество экземпляров всех изданий, получаемых отделением связи
    // (весь каталог, по действующим подпискам, у неполучаемых изданий 0)
    public List<PublicationCopies> PublicationsCopies() {
        using var sqlConnection = new SqlConnection(_connectionString);
        sqlConnection.Open();

        var sqlCommand = new SqlCommand("PublicationsCopies");
        sqlCommand.Connection = sqlConnection;
        sqlCommand.CommandType = CommandType.StoredProcedure;

        return BindToPublicationsCopies(sqlCommand.ExecuteReader());
    } // PublicationsCopies


    // Запрос 2
    // По заданному адресу определить фамилию почтальона, обслуживающего подписчика
    // (квартира на почтальона не влияет, поэтому адрес - улица и дом)
    public List<PostmanAtAddress> PostmanByAddress(string street, string building) {
        using var sqlConnection = new SqlConnection(_connectionString);
        sqlConnection.Open();

        var sqlCommand = new SqlCommand("PostmanByAddress");
        sqlCommand.Connection = sqlConnection;
        sqlCommand.CommandType = CommandType.StoredProcedure;
        sqlCommand.Parameters.AddWithValue("street", street);
        sqlCommand.Parameters.AddWithValue("building", building);

        return BindToPostmen(sqlCommand.ExecuteReader());
    } // PostmanByAddress


    // Запрос 3
    // Какие газеты выписывает гражданин с указанной фамилией, именем, отчеством
    // (паспорт и адрес в выборке различают полных тезок; нет отчества - пустая строка)
    public List<SubscriberNewspaper> NewspapersBySubscriber(string surname, string name, string patronymic) {
        using var sqlConnection = new SqlConnection(_connectionString);
        sqlConnection.Open();

        var sqlCommand = new SqlCommand("NewspapersBySubscriber");
        sqlCommand.Connection = sqlConnection;
        sqlCommand.CommandType = CommandType.StoredProcedure;
        sqlCommand.Parameters.AddWithValue("surname", surname);
        sqlCommand.Parameters.AddWithValue("name", name);
        sqlCommand.Parameters.AddWithValue("patronymic", patronymic);

        return BindToNewspapers(sqlCommand.ExecuteReader());
    } // NewspapersBySubscriber


    // Запрос 4
    // Сколько почтальонов работает в почтовом отделении.
    // Процедура возвращает единственное значение - ExecuteScalar()
    public int WorkingPostmenCount() {
        using var sqlConnection = new SqlConnection(_connectionString);
        sqlConnection.Open();

        var sqlCommand = new SqlCommand("WorkingPostmenCount");
        sqlCommand.Connection = sqlConnection;
        sqlCommand.CommandType = CommandType.StoredProcedure;

        return (int)sqlCommand.ExecuteScalar();
    } // WorkingPostmenCount


    // Запрос 5
    // На каком участке количество экземпляров подписных изданий максимально
    // (при равенстве - все участки с максимумом)
    public List<DistrictCopies> DistrictWithMaxCopies() {
        using var sqlConnection = new SqlConnection(_connectionString);
        sqlConnection.Open();

        var sqlCommand = new SqlCommand("DistrictWithMaxCopies");
        sqlCommand.Connection = sqlConnection;
        sqlCommand.CommandType = CommandType.StoredProcedure;

        return BindToDistrictCopies(sqlCommand.ExecuteReader());
    } // DistrictWithMaxCopies


    // Запрос 6
    // Каков средний срок подписки по каждому изданию
    // (по всем подпискам, только издания, на которые есть подписки)
    public List<PublicationAvgDuration> AvgDurationByPublication() {
        using var sqlConnection = new SqlConnection(_connectionString);
        sqlConnection.Open();

        var sqlCommand = new SqlCommand("AvgDurationByPublication");
        sqlCommand.Connection = sqlConnection;
        sqlCommand.CommandType = CommandType.StoredProcedure;

        return BindToAvgDurations(sqlCommand.ExecuteReader());
    } // AvgDurationByPublication

    #endregion


    #region Справка и отчет

    // Справка
    // Количество подписчиков, газет и журналов, выписанных на текущий момент
    // (по подпискам, оформленным в текущем году)
    public Inquiry SubscriptionsInquiry() {
        using var sqlConnection = new SqlConnection(_connectionString);
        sqlConnection.Open();

        var sqlCommand = new SqlCommand("SubscriptionsInquiry");
        sqlCommand.Connection = sqlConnection;
        sqlCommand.CommandType = CommandType.StoredProcedure;

        // одна запись: TotalSubscribers, TotalNewspapers, TotalMagazines
        SqlDataReader sqlReader = sqlCommand.ExecuteReader();
        sqlReader.Read();

        return new Inquiry(
            sqlReader.GetInt32(0),
            sqlReader.GetInt32(1),
            sqlReader.GetInt32(2)
        );
    } // SubscriptionsInquiry


    // Отчет
    // Отчет о доставке почтой газет и журналов, упорядочен по участкам.
    // Процедура возвращает 4 выборки, переход к следующей выборке - NextResult()
    public Report DeliveryReport() {
        using var sqlConnection = new SqlConnection(_connectionString);
        sqlConnection.Open();

        var sqlCommand = new SqlCommand("DeliveryReport");
        sqlCommand.Connection = sqlConnection;
        sqlCommand.CommandType = CommandType.StoredProcedure;

        SqlDataReader sqlReader = sqlCommand.ExecuteReader();

        // 1. по каждому участку: почтальон и перечень доставляемых изданий
        List<ReportLine> lines = BindToReportLines(sqlReader);

        // 2. по каждому изданию на участке: средний срок и сумма экземпляров
        sqlReader.NextResult();
        List<ReportPublicationTotal> publicationTotals = BindToReportPublicationTotals(sqlReader);

        // 3. по каждому участку: количество различных изданий
        sqlReader.NextResult();
        List<ReportDistrictTotal> districtTotals = BindToReportDistrictTotals(sqlReader);

        // 4. итоги по отделению, одна запись:
        //    TotalPostmen, TotalDistricts, TotalPublications
        sqlReader.NextResult();
        sqlReader.Read();
        return new Report(
            lines, publicationTotals, districtTotals,
            sqlReader.GetInt32(0),
            sqlReader.GetInt32(1),
            sqlReader.GetInt32(2)
        );
    } // DeliveryReport

    #endregion


    #region Прием и увольнение почтальона (заведующий)

    // Прием на работу почтальона.
    // Человек выбирается из People (людей заводит оператор): уволенного ранее
    // процедура восстановит. Участок передается от самого загруженного
    // почтальона, только если у того больше одного участка.
    public void HirePostman(int personId, DateOnly hireDate) {
        Messages.Clear();

        using var sqlConnection = new SqlConnection(_connectionString);
        sqlConnection.InfoMessage += (sender, e) => Messages.Add(e.Message);
        sqlConnection.Open();

        var sqlCommand = new SqlCommand("HirePostman");
        sqlCommand.Connection = sqlConnection;
        sqlCommand.CommandType = CommandType.StoredProcedure;
        sqlCommand.Parameters.AddWithValue("personId", personId);
        sqlCommand.Parameters.AddWithValue("hireDate", hireDate);

        // процедура изменяет данные и не возвращает выборку - ExecuteNonQuery()
        sqlCommand.ExecuteNonQuery();
    } // HirePostman


    // Увольнение почтальона: его участки передаются самым свободным почтальонам,
    // затем ставится дата увольнения (сегодняшняя). Если участки некому передать,
    // процедура откажет - сначала нужно принять почтальона
    public void FirePostman(int employeeId) {
        Messages.Clear();

        using var sqlConnection = new SqlConnection(_connectionString);
        sqlConnection.InfoMessage += (sender, e) => Messages.Add(e.Message);
        sqlConnection.Open();

        var sqlCommand = new SqlCommand("FirePostman");
        sqlCommand.Connection = sqlConnection;
        sqlCommand.CommandType = CommandType.StoredProcedure;
        sqlCommand.Parameters.AddWithValue("employeeId", employeeId);

        sqlCommand.ExecuteNonQuery();
    } // FirePostman

    #endregion


    #region Подписка и квитанции (оператор)

    // Регистрация клиента без квитанции и подписки. Пароль хешируется в приложении.
    public void RegisterSubscriber(
        string surname, string name, string patronymic, string passport,
        string login, string password, string street, string building, int flat) {
        CheckPerson(surname, name, patronymic, passport);
        CheckLength(login, 50, "Логин");
        CheckLength(street, 60, "Улица");
        CheckLength(building, 10, "Номер дома");

        var passwordHash = password == "" ? "" : PasswordHasher.Hash(password);

        using var sqlConnection = new SqlConnection(_connectionString);
        sqlConnection.Open();

        var sqlCommand = new SqlCommand("RegisterSubscriber");
        sqlCommand.Connection = sqlConnection;
        sqlCommand.CommandType = CommandType.StoredProcedure;
        sqlCommand.Parameters.AddWithValue("surname", surname);
        sqlCommand.Parameters.AddWithValue("name", name);
        sqlCommand.Parameters.AddWithValue("patronymic", patronymic);
        sqlCommand.Parameters.AddWithValue("passport", passport);
        sqlCommand.Parameters.AddWithValue("login", login);
        sqlCommand.Parameters.AddWithValue("passwordHash", passwordHash);
        sqlCommand.Parameters.AddWithValue("street", street);
        sqlCommand.Parameters.AddWithValue("building", building);
        sqlCommand.Parameters.AddWithValue("flat", flat);

        sqlCommand.ExecuteNonQuery();
    } // RegisterSubscriber


    // Оформление подписки зарегистрированному клиенту: квитанция с первым изданием.
    // Подписка - с 1-го числа, не задним числом. Возвращает квитанцию целиком
    public ReceiptDocument CreateSubscription(
        int subscriberId, string pubIndex, DateOnly startDate, int duration, int copies) {
        Messages.Clear();
        CheckLength(pubIndex, 12, "Индекс издания");

        using var sqlConnection = new SqlConnection(_connectionString);
        sqlConnection.InfoMessage += (sender, e) => Messages.Add(e.Message);
        sqlConnection.Open();

        var sqlCommand = new SqlCommand("CreateSubscription");
        sqlCommand.Connection = sqlConnection;
        sqlCommand.CommandType = CommandType.StoredProcedure;
        sqlCommand.Parameters.AddWithValue("subscriberId", subscriberId);
        sqlCommand.Parameters.AddWithValue("pubIndex", pubIndex);
        sqlCommand.Parameters.AddWithValue("startDate", startDate);
        sqlCommand.Parameters.AddWithValue("duration", duration);
        sqlCommand.Parameters.AddWithValue("copies", copies);

        // после принятия транзакции процедура вызывает ReceiptDetails:
        // две выборки - шапка и строки квитанции
        return BindToReceipt(sqlCommand.ExecuteReader());
    } // CreateSubscription


    // Добавление следующего издания в квитанцию, выданную сегодня.
    // Возвращает квитанцию целиком с новой общей стоимостью
    public ReceiptDocument AddPublicationToReceipt(int receiptId, string pubIndex,
        DateOnly startDate, int duration, int copies) {
        Messages.Clear();
        CheckLength(pubIndex, 12, "Индекс издания");

        using var sqlConnection = new SqlConnection(_connectionString);
        sqlConnection.InfoMessage += (sender, e) => Messages.Add(e.Message);
        sqlConnection.Open();

        var sqlCommand = new SqlCommand("AddPublicationToReceipt");
        sqlCommand.Connection = sqlConnection;
        sqlCommand.CommandType = CommandType.StoredProcedure;
        sqlCommand.Parameters.AddWithValue("receiptId", receiptId);
        sqlCommand.Parameters.AddWithValue("pubIndex", pubIndex);
        sqlCommand.Parameters.AddWithValue("startDate", startDate);
        sqlCommand.Parameters.AddWithValue("duration", duration);
        sqlCommand.Parameters.AddWithValue("copies", copies);

        return BindToReceipt(sqlCommand.ExecuteReader());
    } // AddPublicationToReceipt



    // Квитанция целиком по номеру, выданному клиенту, например П-2026-17
    public ReceiptDocument ReceiptByNumber(string number) {
        using var sqlConnection = new SqlConnection(_connectionString);
        sqlConnection.Open();

        var sqlCommand = new SqlCommand("ReceiptByNumber");
        sqlCommand.Connection = sqlConnection;
        sqlCommand.CommandType = CommandType.StoredProcedure;
        sqlCommand.Parameters.AddWithValue("number", number);

        return BindToReceipt(sqlCommand.ExecuteReader());
    } // ReceiptByNumber

    #endregion


    #region Новое издание (оператор)

    // Добавление сведений о новом подписном издании.
    // Вид издания задается названием (газета, журнал), индекс должен быть уникальным
    public AddedPublication AddPublication(string pubType, string pubIndex, string title, double price) {
        Messages.Clear();
        CheckLength(pubType, 30, "Вид издания");
        CheckLength(pubIndex, 12, "Индекс издания");
        CheckLength(title, 80, "Название издания");

        using var sqlConnection = new SqlConnection(_connectionString);
        sqlConnection.InfoMessage += (sender, e) => Messages.Add(e.Message);
        sqlConnection.Open();

        var sqlCommand = new SqlCommand("AddPublication");
        sqlCommand.Connection = sqlConnection;
        sqlCommand.CommandType = CommandType.StoredProcedure;
        sqlCommand.Parameters.AddWithValue("pubType", pubType);
        sqlCommand.Parameters.AddWithValue("pubIndex", pubIndex);
        sqlCommand.Parameters.AddWithValue("title", title);
        sqlCommand.Parameters.AddWithValue("price", price);

        // добавленное издание, одна запись: PubIndex, Title, PublicationType, Price
        SqlDataReader sqlReader = sqlCommand.ExecuteReader();
        if (!sqlReader.Read()) {
            throw new Exception("Процедура AddPublication не вернула добавленное издание.");
        } // if

        return new AddedPublication(
            sqlReader.GetString(0),
            sqlReader.GetString(1),
            sqlReader.GetString(2),
            sqlReader.GetDouble(3)
        );
    } // AddPublication

    #endregion


    #region Представления

    // Работники с ФИО, инициалами и ролью - представление ViewEmployees
    public List<ViewEmployee> EmployeesGetAll() {
        using var sqlConnection = new SqlConnection(_connectionString);
        sqlConnection.Open();

        var sqlCommand = new SqlCommand("""
            select
                Id, PersonId, RoleId, EmployeeSurname, EmployeeName, EmployeePatronymic,
                EmployeeShortName, Passport, RoleName, HireDate, FireDate
            from
                ViewEmployees
            order by
                Id;
            """);
        sqlCommand.Connection = sqlConnection;

        return BindToEmployees(sqlCommand.ExecuteReader());
    } // EmployeesGetAll


    // Каталог изданий с видом издания - представление ViewPublications.
    // Каталог видят все, в том числе гость
    public List<ViewPublication> PublicationsGetAll() {
        using var sqlConnection = new SqlConnection(_connectionString);
        sqlConnection.Open();

        var sqlCommand = new SqlCommand("""
            select
                Id, PublicationTypeId, PubIndex, Title, PublicationType, Price
            from
                ViewPublications
            order by
                PublicationType, Title;
            """);
        sqlCommand.Connection = sqlConnection;

        return BindToPublications(sqlCommand.ExecuteReader());
    } // PublicationsGetAll


    // Участки с почтальоном - представление ViewDistricts
    public List<ViewDistrict> DistrictsGetAll() {
        using var sqlConnection = new SqlConnection(_connectionString);
        sqlConnection.Open();

        var sqlCommand = new SqlCommand("""
            select
                Id, PostmanId, [Number], PostmanSurname, PostmanName,
                PostmanPatronymic, PostmanShortName
            from
                ViewDistricts
            order by
                [Number];
            """);
        sqlCommand.Connection = sqlConnection;

        return BindToDistricts(sqlCommand.ExecuteReader());
    } // DistrictsGetAll



    // Участок почтальона с адресами - для роли "почтальон"
    public List<ViewHouse> HousesByPostman(int postmanId) {
        using var sqlConnection = new SqlConnection(_connectionString);
        sqlConnection.Open();

        var sqlCommand = new SqlCommand("""
            select
                Id, StreetId, DistrictId, PostmanId, Street, Building, DistrictNumber,
                PostmanSurname, PostmanName, PostmanPatronymic, PostmanShortName
            from
                ViewHouses
            where
                PostmanId = @postmanId
            order by
                DistrictNumber, Street, Building;
            """);
        sqlCommand.Connection = sqlConnection;
        sqlCommand.Parameters.AddWithValue("postmanId", postmanId);

        return BindToHouses(sqlCommand.ExecuteReader());
    } // HousesByPostman


    // Подписчики с адресом, участком и почтальоном - представление ViewSubscribers
    public List<ViewSubscriber> SubscribersGetAll() {
        using var sqlConnection = new SqlConnection(_connectionString);
        sqlConnection.Open();

        var sqlCommand = new SqlCommand("""
            select
                Id, PersonId, HouseId, DistrictId, PostmanId,
                SubscriberSurname, SubscriberName, SubscriberPatronymic, Passport,
                Street, Building, Flat, [Address], DistrictNumber,
                PostmanSurname, PostmanShortName
            from
                ViewSubscribers
            order by
                SubscriberSurname, SubscriberName, SubscriberPatronymic;
            """);
        sqlCommand.Connection = sqlConnection;

        return BindToSubscribers(sqlCommand.ExecuteReader());
    } // SubscribersGetAll


    // Клиенты для оформления подписки: идентификатор, ФИО и адрес
    public List<SubscriptionClient> SubscriptionClientsGetAll() {
        using var sqlConnection = new SqlConnection(_connectionString);
        sqlConnection.Open();

        var sqlCommand = new SqlCommand("""
            select
                Id, SubscriberSurname, SubscriberName, SubscriberPatronymic, [Address], Passport
            from
                ViewSubscribers
            order by
                SubscriberSurname, SubscriberName, SubscriberPatronymic, Id;
            """);
        sqlCommand.Connection = sqlConnection;

        using var sqlReader = sqlCommand.ExecuteReader();
        List<SubscriptionClient> subscribers = [];
        while (sqlReader.Read()) {
            subscribers.Add(new SubscriptionClient(
                sqlReader.GetInt32(0), sqlReader.GetString(1), sqlReader.GetString(2),
                sqlReader.GetString(3), sqlReader.GetString(4), sqlReader.GetString(5)
            ));
        } // while
        return subscribers;
    } // SubscriptionClientsGetAll



    // Вся история подписки подписчика - для раздела "Мои подписки"
    public List<ViewSubscription> SubscriptionsBySubscriber(int subscriberId) {
        using var sqlConnection = new SqlConnection(_connectionString);
        sqlConnection.Open();

        var sqlCommand = new SqlCommand("""
            select
                Id, ReceiptId, PublicationId, SubscriberId, DistrictId, PostmanId,
                ReceiptNumber, IssueDate, SubscriberSurname, SubscriberName, SubscriberPatronymic,
                Passport, [Address], DistrictNumber, PostmanShortName, PubIndex, Title,
                PublicationType, Price, StartDate, Duration, EndDate, Copies, Cost
            from
                ViewSubscriptions
            where
                SubscriberId = @subscriberId
            order by
                StartDate desc, Title;
            """);
        sqlCommand.Connection = sqlConnection;
        sqlCommand.Parameters.AddWithValue("subscriberId", subscriberId);

        return BindToSubscriptions(sqlCommand.ExecuteReader());
    } // SubscriptionsBySubscriber

    #endregion


    #region Проверка строк перед вызовом процедуры

    // Строка длиннее параметра процедуры была бы молча обрезана сервером:
    // например, два разных длинных паспорта слились бы в один
    private void CheckLength(string value, int maxLength, string field) {
        if (value.Length > maxLength) {
            throw new Exception($"{field}: не больше {maxLength} символов.");
        } // if
    } // CheckLength


    // ФИО и паспорт человека - длины, как в таблице People
    private void CheckPerson(string surname, string name, string patronymic, string passport) {
        CheckLength(surname, 60, "Фамилия");
        CheckLength(name, 50, "Имя");
        CheckLength(patronymic, 60, "Отчество");
        CheckLength(passport, 15, "Паспорт");
    } // CheckPerson

    #endregion


    #region Привязка данных, полученных в SQL-запросах, к коллекциям
    // Просмотр выборки в sqlReader выполняем только один раз и только от начала к концу.
    // Если выборка пустая, Read() сразу вернет false и список останется пустым.
    // Номер столбца при чтении - по списку столбцов в select

    // Запрос 1. PubIndex, Title, PublicationType, TotalCopies
    private List<PublicationCopies> BindToPublicationsCopies(SqlDataReader sqlReader) {
        List<PublicationCopies> publications = [];
        while (sqlReader.Read()) {
            publications.Add(new PublicationCopies(
                sqlReader.GetString(0),
                sqlReader.GetString(1),
                sqlReader.GetString(2),
                sqlReader.GetInt32(3)
            ));
        } // while

        return publications;
    } // BindToPublicationsCopies


    // Запрос 2. Street, Building, DistrictNumber, PostmanSurname, PostmanName, PostmanPatronymic
    private List<PostmanAtAddress> BindToPostmen(SqlDataReader sqlReader) {
        List<PostmanAtAddress> postmen = [];
        while (sqlReader.Read()) {
            postmen.Add(new PostmanAtAddress(
                sqlReader.GetString(0),
                sqlReader.GetString(1),
                sqlReader.GetInt32(2),
                sqlReader.GetString(3),
                sqlReader.GetString(4),
                sqlReader.GetString(5)
            ));
        } // while

        return postmen;
    } // BindToPostmen


    // Запрос 3. SubscriberSurname, SubscriberName, SubscriberPatronymic, Passport,
    //           Address, PubIndex, Title, StartDate, Duration, Copies
    private List<SubscriberNewspaper> BindToNewspapers(SqlDataReader sqlReader) {
        List<SubscriberNewspaper> newspapers = [];
        while (sqlReader.Read()) {
            newspapers.Add(new SubscriberNewspaper(
                sqlReader.GetString(0),
                sqlReader.GetString(1),
                sqlReader.GetString(2),
                sqlReader.GetString(3),
                sqlReader.GetString(4),
                sqlReader.GetString(5),
                sqlReader.GetString(6),
                DateOnly.FromDateTime(sqlReader.GetDateTime(7)),
                sqlReader.GetInt32(8),
                sqlReader.GetInt32(9)
            ));
        } // while

        return newspapers;
    } // BindToNewspapers


    // Запрос 5. DistrictNumber, PostmanShortName, TotalCopies
    private List<DistrictCopies> BindToDistrictCopies(SqlDataReader sqlReader) {
        List<DistrictCopies> districts = [];
        while (sqlReader.Read()) {
            districts.Add(new DistrictCopies(
                sqlReader.GetInt32(0),
                sqlReader.GetString(1),
                sqlReader.GetInt32(2)
            ));
        } // while

        return districts;
    } // BindToDistrictCopies


    // Запрос 6. PubIndex, Title, PublicationType, AvgDuration.
    // AvgDuration в базе decimal (avg от Duration * 1.0), поэтому GetDecimal()
    private List<PublicationAvgDuration> BindToAvgDurations(SqlDataReader sqlReader) {
        List<PublicationAvgDuration> publications = [];
        while (sqlReader.Read()) {
            publications.Add(new PublicationAvgDuration(
                sqlReader.GetString(0),
                sqlReader.GetString(1),
                sqlReader.GetString(2),
                sqlReader.GetDecimal(3)
            ));
        } // while

        return publications;
    } // BindToAvgDurations


    // Отчет, выборка 1. DistrictNumber, PostmanShortName, PubIndex, Title,
    //                   Address, Duration, Copies
    private List<ReportLine> BindToReportLines(SqlDataReader sqlReader) {
        List<ReportLine> lines = [];
        while (sqlReader.Read()) {
            lines.Add(new ReportLine(
                sqlReader.GetInt32(0),
                sqlReader.GetString(1),
                sqlReader.GetString(2),
                sqlReader.GetString(3),
                sqlReader.GetString(4),
                sqlReader.GetInt32(5),
                sqlReader.GetInt32(6)
            ));
        } // while

        return lines;
    } // BindToReportLines


    // Отчет, выборка 2. DistrictNumber, PubIndex, Title, AvgDuration (decimal), TotalCopies
    private List<ReportPublicationTotal> BindToReportPublicationTotals(SqlDataReader sqlReader) {
        List<ReportPublicationTotal> totals = [];
        while (sqlReader.Read()) {
            totals.Add(new ReportPublicationTotal(
                sqlReader.GetInt32(0),
                sqlReader.GetString(1),
                sqlReader.GetString(2),
                sqlReader.GetDecimal(3),
                sqlReader.GetInt32(4)
            ));
        } // while

        return totals;
    } // BindToReportPublicationTotals


    // Отчет, выборка 3. DistrictNumber, PostmanShortName, TotalPublications
    private List<ReportDistrictTotal> BindToReportDistrictTotals(SqlDataReader sqlReader) {
        List<ReportDistrictTotal> totals = [];
        while (sqlReader.Read()) {
            totals.Add(new ReportDistrictTotal(
                sqlReader.GetInt32(0),
                sqlReader.GetString(1),
                sqlReader.GetInt32(2)
            ));
        } // while

        return totals;
    } // BindToReportDistrictTotals


    // Квитанция целиком - две выборки процедуры ReceiptDetails
    // (ее же вызывают CreateSubscription, AddPublicationToReceipt, ReceiptByNumber)
    private ReceiptDocument BindToReceipt(SqlDataReader sqlReader) {
        // выборка 1 - шапка квитанции, одна запись:
        // Id, Number, IssueDate, Subscriber, Address, TotalCost
        if (!sqlReader.Read()) {
            throw new Exception("Процедура не вернула квитанцию.");
        } // if

        int id = sqlReader.GetInt32(0);
        string number = sqlReader.GetString(1);
        DateOnly issueDate = DateOnly.FromDateTime(sqlReader.GetDateTime(2));
        string subscriber = sqlReader.GetString(3);
        string address = sqlReader.GetString(4);
        double totalCost = sqlReader.GetDouble(5);

        // выборка 2 - строки квитанции:
        // PubIndex, Title, PublicationType, StartDate, Duration, Copies, Price, Cost
        sqlReader.NextResult();
        List<ReceiptLine> lines = [];
        while (sqlReader.Read()) {
            lines.Add(new ReceiptLine(
                sqlReader.GetString(0),
                sqlReader.GetString(1),
                sqlReader.GetString(2),
                DateOnly.FromDateTime(sqlReader.GetDateTime(3)),
                sqlReader.GetInt32(4),
                sqlReader.GetInt32(5),
                sqlReader.GetDouble(6),
                sqlReader.GetDouble(7)
            ));
        } // while

        return new ReceiptDocument(id, number, issueDate, subscriber, address, totalCost, lines);
    } // BindToReceipt


    // ViewEmployees
    private List<ViewEmployee> BindToEmployees(SqlDataReader sqlReader) {
        List<ViewEmployee> employees = [];
        while (sqlReader.Read()) {
            employees.Add(new ViewEmployee(
                sqlReader.GetInt32(0),
                sqlReader.GetInt32(1),
                sqlReader.GetInt32(2),
                sqlReader.GetString(3),
                sqlReader.GetString(4),
                sqlReader.GetString(5),
                sqlReader.GetString(6),
                sqlReader.GetString(7),
                sqlReader.GetString(8),
                DateOnly.FromDateTime(sqlReader.GetDateTime(9)),
                // дата увольнения: null - работает
                sqlReader.IsDBNull(10) ? null : DateOnly.FromDateTime(sqlReader.GetDateTime(10))
            ));
        } // while

        return employees;
    } // BindToEmployees


    // ViewPublications
    private List<ViewPublication> BindToPublications(SqlDataReader sqlReader) {
        List<ViewPublication> publications = [];
        while (sqlReader.Read()) {
            publications.Add(new ViewPublication(
                sqlReader.GetInt32(0),
                sqlReader.GetInt32(1),
                sqlReader.GetString(2),
                sqlReader.GetString(3),
                sqlReader.GetString(4),
                sqlReader.GetDouble(5)
            ));
        } // while

        return publications;
    } // BindToPublications


    // ViewDistricts
    private List<ViewDistrict> BindToDistricts(SqlDataReader sqlReader) {
        List<ViewDistrict> districts = [];
        while (sqlReader.Read()) {
            districts.Add(new ViewDistrict(
                sqlReader.GetInt32(0),
                sqlReader.GetInt32(1),
                sqlReader.GetInt32(2),
                sqlReader.GetString(3),
                sqlReader.GetString(4),
                sqlReader.GetString(5),
                sqlReader.GetString(6)
            ));
        } // while

        return districts;
    } // BindToDistricts


    // ViewHouses
    private List<ViewHouse> BindToHouses(SqlDataReader sqlReader) {
        List<ViewHouse> houses = [];
        while (sqlReader.Read()) {
            houses.Add(new ViewHouse(
                sqlReader.GetInt32(0),
                sqlReader.GetInt32(1),
                sqlReader.GetInt32(2),
                sqlReader.GetInt32(3),
                sqlReader.GetString(4),
                sqlReader.GetString(5),
                sqlReader.GetInt32(6),
                sqlReader.GetString(7),
                sqlReader.GetString(8),
                sqlReader.GetString(9),
                sqlReader.GetString(10)
            ));
        } // while

        return houses;
    } // BindToHouses


    // ViewSubscribers
    private List<ViewSubscriber> BindToSubscribers(SqlDataReader sqlReader) {
        List<ViewSubscriber> subscribers = [];
        while (sqlReader.Read()) {
            subscribers.Add(new ViewSubscriber(
                sqlReader.GetInt32(0),
                sqlReader.GetInt32(1),
                sqlReader.GetInt32(2),
                sqlReader.GetInt32(3),
                sqlReader.GetInt32(4),
                sqlReader.GetString(5),
                sqlReader.GetString(6),
                sqlReader.GetString(7),
                sqlReader.GetString(8),
                sqlReader.GetString(9),
                sqlReader.GetString(10),
                sqlReader.GetInt32(11),
                sqlReader.GetString(12),
                sqlReader.GetInt32(13),
                sqlReader.GetString(14),
                sqlReader.GetString(15)
            ));
        } // while

        return subscribers;
    } // BindToSubscribers


    // ViewSubscriptions
    private List<ViewSubscription> BindToSubscriptions(SqlDataReader sqlReader) {
        List<ViewSubscription> subscriptions = [];
        while (sqlReader.Read()) {
            subscriptions.Add(new ViewSubscription(
                sqlReader.GetInt32(0),
                sqlReader.GetInt32(1),
                sqlReader.GetInt32(2),
                sqlReader.GetInt32(3),
                sqlReader.GetInt32(4),
                sqlReader.GetInt32(5),
                sqlReader.GetString(6),
                DateOnly.FromDateTime(sqlReader.GetDateTime(7)),
                sqlReader.GetString(8),
                sqlReader.GetString(9),
                sqlReader.GetString(10),
                sqlReader.GetString(11),
                sqlReader.GetString(12),
                sqlReader.GetInt32(13),
                sqlReader.GetString(14),
                sqlReader.GetString(15),
                sqlReader.GetString(16),
                sqlReader.GetString(17),
                sqlReader.GetDouble(18),
                DateOnly.FromDateTime(sqlReader.GetDateTime(19)),
                sqlReader.GetInt32(20),
                DateOnly.FromDateTime(sqlReader.GetDateTime(21)),
                sqlReader.GetInt32(22),
                sqlReader.GetDouble(23)
            ));
        } // while

        return subscriptions;
    } // BindToSubscriptions

    #endregion

} // class QueriesController
