using DbEntitiesContext.Context;
using DbEntitiesContext.Infrastructure;
using DbEntitiesContext.Models;
using Microsoft.EntityFrameworkCore;

namespace DbEntitiesContext.Controllers;

// Доступ к базе данных средствами EF Core: справочники, каталог, учетные записи.
// Прием и увольнение почтальона, подписка, квитанции, новое издание -
// только процедурами через QueriesController.
// Каждый запрос читает данные в отдельном контексте, так как их меняют процедуры.
public class PostController
{
    #region Справочники

    // Роли: 1 - заведующий, 2 - оператор, 3 - почтальон, 4 - подписчик
    public List<Role> GetRolesAll() {
        using var db = new PostContext();
        return [.. db.Roles
            .OrderBy(role => role.Id)
        ];
    } // GetRolesAll


    // Улицы - для выбора адреса
    public List<Street> GetStreetsAll() {
        using var db = new PostContext();
        return [.. db.Streets
            .OrderBy(street => street.Name)
        ];
    } // GetStreetsAll


    // Виды изданий - для добавления издания в каталог
    public List<PublicationType> GetPublicationTypesAll() {
        using var db = new PostContext();
        return [.. db.PublicationTypes
            .OrderBy(type => type.Name)
        ];
    } // GetPublicationTypesAll


    // Дома с улицами и участками
    public List<House> GetHousesAll() {
        using var db = new PostContext();
        return [.. db.Houses
            .Include(house => house.Street)
            .Include(house => house.District)
            .OrderBy(house => house.Street.Name)
            .ThenBy(house => house.Building)
        ];
    } // GetHousesAll
    #endregion
    #region Подписчики и квитанции

    // Кандидаты для приема на работу: люди, которые сейчас не работают
    // (работника нет или он уволен). Людей заводит оператор, заведующий
    // выбирает человека из этого списка.
    public List<Person> GetHireCandidates() {
        using var db = new PostContext();
        return db.People
            .Include(person => person.Employee)
            .Where(person => person.Employee == null || person.Employee.FireDate != null)
            .OrderBy(person => person.Surname)
            .ThenBy(person => person.Name)
            .ToList();
    } // GetHireCandidates


    // Для поиска нужны все квитанции, для дополнения - только сегодняшние
    public List<string> GetReceiptNumbers(bool todayOnly = false) {
        using var db = new PostContext();
        return [.. db.Receipts
            .Where(receipt => !todayOnly || receipt.IssueDate == DateOnly.FromDateTime(DateTime.Today))
            .OrderByDescending(receipt => receipt.Id)
            .Select(receipt => receipt.Number)
        ];
    } // GetReceiptNumbers
    #endregion


    #region Учетные записи
    // У каждого человека одна учетная запись с одной ролью (Users.RoleId),
    // ее заводит оператор вместе с человеком; пароль хеширует приложение

    // Учетная запись по логину вместе с личными данными, работой и подпиской -
    // по ним определяется роль при входе
    public User? FindUserByLogin(string login) {
        using var db = new PostContext();
        return db.Users
            .Include(user => user.Person)
            .ThenInclude(person => person.Employee)
            .Include(user => user.Person)
            .ThenInclude(person => person.Subscriber)
            .FirstOrDefault(user => user.Login == login);
    } // FindUserByLogin


    // Вход в программу: учетная запись, если логин и пароль верны, иначе null
    public User? Login(string login, string password) {
        var user = FindUserByLogin(login);
        if (user == null || !PasswordHasher.Verify(password, user.PasswordHash)) {
            return null;
        } // if

        return user;
    } // Login


    // Роль при входе - из учетной записи: у каждого пользователя одна роль.
    // null - учетной записи нет, вход запрещен
    public RoleIds? GetRoleId(Person person) => (RoleIds?)person.User?.RoleId;


    // Роль при входе по учетной записи, полученной методом FindUserByLogin или Login
    public RoleIds GetRoleId(User user) => (RoleIds)user.RoleId;

    // Учетные записи заводит оператор вместе с человеком (RegisterSubscriber),
    // пароль в приложении не меняется.

    #endregion

} // class PostController
