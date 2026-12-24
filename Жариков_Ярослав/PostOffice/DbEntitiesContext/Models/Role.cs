using DbEntitiesContext.Models.Configurations;
using Microsoft.EntityFrameworkCore;

namespace DbEntitiesContext.Models;

// Роль: 1 - заведующий, 2 - оператор, 3 - почтальон, 4 - подписчик.
// Роль хранится только в учетной записи (User.RoleId), у каждого пользователя одна роль

// Атрибут задания класса конфигурирования сущности
[EntityTypeConfiguration(typeof(RoleConfiguration))]
public class Role(int id, string name)
{
    #region Поля сущности, проецируются на столбцы таблицы базы данных
    // Идентификатор задается явно, без автоинкремента
    public int Id { get; set; } = id;

    // Название роли
    public string Name { get; set; } = name;
    #endregion


    #region Связные, навигационные свойства
    // Одну роль имеют много учетных записей
    public List<User> Users { get; set; } = [];
    #endregion

    public Role() : this(0, "без названия") { }
} // class Role
