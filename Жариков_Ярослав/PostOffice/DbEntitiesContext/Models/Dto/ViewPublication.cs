namespace DbEntitiesContext.Models.Dto;

// DTO: Data transfer object для представления ViewPublications
// каталог изданий с видом издания
// record - т.к. поля объекта не планируем менять
public record ViewPublication(
    int    Id,
    int    PublicationTypeId,
    string PubIndex,                          // индекс по каталогу
    string Title,
    string PublicationType,                   // газета, журнал
    double Price                              // цена за месяц за экземпляр
) {
    public string IndexAndTitle => $"{PubIndex} · {Title}";
} // record ViewPublication
