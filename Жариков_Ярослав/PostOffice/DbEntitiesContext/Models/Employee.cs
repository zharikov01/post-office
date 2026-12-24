using DbEntitiesContext.Models.Configurations;
using Microsoft.EntityFrameworkCore;

namespace DbEntitiesContext.Models;

// Работник почтового отделения: прием и увольнение.
// Роли у работника нет - она в учетной записи человека (User.RoleId):
// работающий почтальон - работник без даты увольнения с ролью 3.
// Уволенный работник не удаляется, у него заполнена дата увольнения.
// Принимать и увольнять почтальонов - только процедурами HirePostman
// и FirePostman (QueriesController), они раздают участки

// Атрибут задания класса конфигурирования сущности
[EntityTypeConfiguration(typeof(EmployeeConfiguration))]
public class Employee(int id, int personId, DateOnly hireDate, DateOnly? fireDate)
{
    #region Поля сущности, проецируются на столбцы таблицы базы данных
    public int Id { get; set; } = id;

    // Дата приема на работу
    public DateOnly HireDate { get; set; } = hireDate;

    // Дата увольнения, null - работает
    public DateOnly? FireDate { get; set; } = fireDate;
    #endregion


    #region Связные, навигационные свойства
    // Личные данные, отношение "один к одному"
    public int PersonId { get; set; } = personId;
    public Person Person { get; set; } = null!;

    // Участки почтальона, не больше 5 (триггеры onInsertDistricts, onUpdateDistricts)
    public List<District> Districts { get; set; } = [];
    #endregion


    #region Вычисляемые свойства, в таблице их нет
    // Работает ли сейчас
    public bool IsWorking => FireDate == null;
    #endregion

    public Employee() : this(0, 1, DateOnly.FromDateTime(DateTime.Now), null) { }
} // class Employee
