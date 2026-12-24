using DbEntitiesContext.Models.Configurations;
using Microsoft.EntityFrameworkCore;

namespace DbEntitiesContext.Models;

// Квитанция, выданная подписчику при оформлении подписки.
// Общую стоимость считает функция базы receiptCost,
// квитанцию целиком выдает процедура ReceiptDetails (QueriesController)

// Атрибут задания класса конфигурирования сущности
[EntityTypeConfiguration(typeof(ReceiptConfiguration))]
public class Receipt(int id, int subscriberId, DateOnly issueDate)
{
    #region Поля сущности, проецируются на столбцы таблицы базы данных
    public int Id { get; set; } = id;

    // Дата выдачи квитанции
    public DateOnly IssueDate { get; set; } = issueDate;

    // Номер квитанции П-<год выдачи>-<Id>, например П-2026-21.
    // Вычисляемый столбец: номер формирует база, EF Core его только читает
    public string Number { get; set; } = "";
    #endregion


    #region Связные, навигационные свойства
    // Подписчик, получивший квитанцию
    public int SubscriberId { get; set; } = subscriberId;
    public Subscriber Subscriber { get; set; } = null!;

    // Строки подписки: что выписано, с какой даты и на какой срок
    public List<Subscription> Subscriptions { get; set; } = [];
    #endregion

    public Receipt() : this(0, 1, DateOnly.FromDateTime(DateTime.Now)) { }
} // class Receipt
