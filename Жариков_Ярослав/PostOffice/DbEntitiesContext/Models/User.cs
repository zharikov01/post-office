using DbEntitiesContext.Models.Configurations;
using Microsoft.EntityFrameworkCore;

namespace DbEntitiesContext.Models;

// Учетная запись для входа в программу: у каждого человека одна учетная запись
// с одной ролью (1 - заведующий, 2 - оператор, 3 - почтальон, 4 - подписчик).
// Новому человеку ее заводит оператор при регистрации (RegisterSubscriber).
// Прием ставит роль 3, увольнение - 4; пароль не меняется.
// Гость в базе не хранится, это режим приложения

// Атрибут задания класса конфигурирования сущности
[EntityTypeConfiguration(typeof(UserConfiguration))]
public class User(int id, int personId, string login, string passwordHash, int roleId)
{
    #region Поля сущности, проецируются на столбцы таблицы базы данных
    public int Id { get; set; } = id;

    // Логин, уникальный
    public string Login { get; set; } = login;

    // Хеш пароля, сам пароль не хранится (PasswordHasher)
    public string PasswordHash { get; set; } = passwordHash;
    #endregion


    #region Связные, навигационные свойства
    // Личные данные, отношение "один к одному": у человека одна учетная запись
    public int PersonId { get; set; } = personId;
    public Person Person { get; set; } = null!;

    // Роль: 1 - заведующий, 2 - оператор, 3 - почтальон, 4 - подписчик
    public int RoleId { get; set; } = roleId;
    public Role Role { get; set; } = null!;
    #endregion

    public User() : this(0, 1, "user", "", 4) { }
} // class User
