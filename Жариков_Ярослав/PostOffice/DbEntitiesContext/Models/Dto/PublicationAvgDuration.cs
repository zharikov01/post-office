namespace DbEntitiesContext.Models.Dto;

// DTO: результат запроса 6 (процедура AvgDurationByPublication)
// средний срок подписки по каждому изданию, на которое есть подписки
// record - т.к. поля объекта не планируем менять
public record PublicationAvgDuration(
    string  PubIndex,
    string  Title,
    string  PublicationType,
    decimal AvgDuration                       // в базе decimal: avg(Duration * 1.0)
);
