using DbEntitiesContext.Models.Configurations;
using Microsoft.EntityFrameworkCore;

namespace DbEntitiesContext.Models;

// Подписчик: человек с адресом доставки.
// Оформлять подписку - только процедурой CreateSubscription (QueriesController):
// она в одной транзакции добавляет квитанцию и строку подписки известному подписчику.

// Атрибут задания класса конфигурирования сущности
[EntityTypeConfiguration(typeof(SubscriberConfiguration))]
public class Subscriber(int id, int personId, int houseId, int flat)
{
    #region Поля сущности, проецируются на столбцы таблицы базы данных
    public int Id { get; set; } = id;

    // Номер квартиры, 0 для частного дома
    public int Flat { get; set; } = flat;
    #endregion


    #region Связные, навигационные свойства
    // Личные данные, отношение "один к одному"
    public int PersonId { get; set; } = personId;
    public Person Person { get; set; } = null!;

    // Дом, в котором живет подписчик
    public int HouseId { get; set; } = houseId;
    public House House { get; set; } = null!;

    // Квитанции подписчика - вся история подписки
    public List<Receipt> Receipts { get; set; } = [];
    #endregion

    public Subscriber() : this(0, 1, 1, 0) { }
} // class Subscriber
