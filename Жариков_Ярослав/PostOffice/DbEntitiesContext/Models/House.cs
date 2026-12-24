using DbEntitiesContext.Models.Configurations;
using Microsoft.EntityFrameworkCore;

namespace DbEntitiesContext.Models;

// Дом, относится к участку.
// Квартира - свойство жильца, поэтому она хранится у подписчика

// Атрибут задания класса конфигурирования сущности
[EntityTypeConfiguration(typeof(HouseConfiguration))]
public class House(int id, int streetId, string building, int districtId)
{
    #region Поля сущности, проецируются на столбцы таблицы базы данных
    public int Id { get; set; } = id;

    // Номер дома: 12, 12А, 5к2
    public string Building { get; set; } = building;
    #endregion


    #region Связные, навигационные свойства
    // Улица
    public int StreetId { get; set; } = streetId;
    public Street Street { get; set; } = null!;

    // Участок, к которому относится дом
    public int DistrictId { get; set; } = districtId;
    public District District { get; set; } = null!;

    // Подписчики, живущие в доме
    public List<Subscriber> Subscribers { get; set; } = [];
    #endregion

    public House() : this(0, 1, "1", 1) { }
} // class House
