namespace DbEntitiesContext.Models.Dto;

// DTO: издание, добавленное в каталог (процедура AddPublication)
// record - т.к. поля объекта не планируем менять
public record AddedPublication(
    string PubIndex,
    string Title,
    string PublicationType,
    double Price
);
