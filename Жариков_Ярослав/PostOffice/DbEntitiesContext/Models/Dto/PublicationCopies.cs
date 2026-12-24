namespace DbEntitiesContext.Models.Dto;

// DTO: результат запроса 1 (процедура PublicationsCopies)
// наименование и количество экземпляров всех изданий, получаемых отделением
// record - т.к. поля объекта не планируем менять
public record PublicationCopies(
    string PubIndex,
    string Title,
    string PublicationType,
    int    TotalCopies                        // экземпляров по действующим подпискам
);
