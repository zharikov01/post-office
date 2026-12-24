using DbEntitiesContext.Models.Configurations;
using Microsoft.EntityFrameworkCore;

namespace DbEntitiesContext.Models;

// Подписное издание из каталога.
// Цена не редактируется (по заданию оператор только добавляет издания),
// поэтому старые квитанции не меняются

// Атрибут задания класса конфигурирования сущности
[EntityTypeConfiguration(typeof(PublicationConfiguration))]
public class Publication(int id, int publicationTypeId, string pubIndex, string title, double price)
{
    #region Поля сущности, проецируются на столбцы таблицы базы данных
    public int Id { get; set; } = id;

    // Индекс издания по каталогу, уникальный
    public string PubIndex { get; set; } = pubIndex;

    // Название издания
    public string Title { get; set; } = title;

    // Подписная цена за 1 месяц за 1 экземпляр
    public double Price { get; set; } = price;
    #endregion


    #region Связные, навигационные свойства
    // Вид издания
    public int PublicationTypeId { get; set; } = publicationTypeId;
    public PublicationType PublicationType { get; set; } = null!;

    // Строки подписки на это издание
    public List<Subscription> Subscriptions { get; set; } = [];
    #endregion

    public Publication() : this(0, 1, "00000", "без названия", 1) { }
} // class Publication
