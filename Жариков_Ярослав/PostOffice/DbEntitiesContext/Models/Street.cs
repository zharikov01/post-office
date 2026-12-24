using DbEntitiesContext.Models.Configurations;
using Microsoft.EntityFrameworkCore;

namespace DbEntitiesContext.Models;

// Улица, обслуживаемая отделением

// Атрибут задания класса конфигурирования сущности
[EntityTypeConfiguration(typeof(StreetConfiguration))]
public class Street(int id, string name)
{
    #region Поля сущности, проецируются на столбцы таблицы базы данных
    public int Id { get; set; } = id;

    // Название улицы вместе с видом: ул. Артема, пр. Ватутина
    public string Name { get; set; } = name;
    #endregion


    #region Связные, навигационные свойства
    // На одной улице много домов
    public List<House> Houses { get; set; } = [];
    #endregion

    public Street() : this(0, "без названия") { }
} // class Street
