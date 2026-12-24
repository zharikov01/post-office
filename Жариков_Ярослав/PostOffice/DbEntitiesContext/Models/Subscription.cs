using DbEntitiesContext.Models.Configurations;
using Microsoft.EntityFrameworkCore;

namespace DbEntitiesContext.Models;

// Строка подписки: что выписано по квитанции, с какой даты и на какой срок.
// Стоимость не хранится: цена * срок * экземпляры (Cost в ViewSubscriptions)

// Атрибут задания класса конфигурирования сущности
[EntityTypeConfiguration(typeof(SubscriptionConfiguration))]
public class Subscription(
    int id,
    int receiptId,
    int publicationId,
    DateOnly startDate, // дата начала подписки
    int duration,       // срок подписки, месяцев, от 1 до 12
    int copies          // количество экземпляров
) {
    #region Поля сущности, проецируются на столбцы таблицы базы данных
    public int Id { get; set; } = id;

    // Дата начала подписки
    public DateOnly StartDate { get; set; } = startDate;

    // Срок подписки, месяцев, от 1 до 12
    public int Duration { get; set; } = duration;

    // Количество экземпляров
    public int Copies { get; set; } = copies;
    #endregion


    #region Связные, навигационные свойства
    // Квитанция, по которой выписано издание
    public int ReceiptId { get; set; } = receiptId;
    public Receipt Receipt { get; set; } = null!;

    // Выписанное издание
    public int PublicationId { get; set; } = publicationId;
    public Publication Publication { get; set; } = null!;
    #endregion


    #region Вычисляемые свойства, в таблице их нет
    // Первый день после окончания подписки, как EndDate в ViewSubscriptions
    public DateOnly EndDate => StartDate.AddMonths(Duration);

    // Последний день подписки - для вывода "по дд.мм.гггг"
    public DateOnly LastDate => EndDate.AddDays(-1);
    #endregion

    public Subscription() : this(0, 1, 1, DateOnly.FromDateTime(DateTime.Now), 1, 1) { }
} // class Subscription
