using DbEntitiesContext.Models.Configurations;
using Microsoft.EntityFrameworkCore;

namespace DbEntitiesContext.Models;

// Участок: несколько домов, которые обслуживает один почтальон.
// Закрепить участок можно только за работающим почтальоном,
// у почтальона не больше 5 участков (триггеры onInsertDistricts, onUpdateDistricts)

// Атрибут задания класса конфигурирования сущности
[EntityTypeConfiguration(typeof(DistrictConfiguration))]
public class District(int id, int number, int postmanId)
{
    #region Поля сущности, проецируются на столбцы таблицы базы данных
    public int Id { get; set; } = id;

    // Номер участка, по нему упорядочен отчет о доставке
    public int Number { get; set; } = number;
    #endregion


    #region Связные, навигационные свойства
    // Почтальон, обслуживающий участок
    public int PostmanId { get; set; } = postmanId;
    public Employee Postman { get; set; } = null!;

    // Дома участка
    public List<House> Houses { get; set; } = [];
    #endregion

    public District() : this(0, 1, 1) { }
} // class District
