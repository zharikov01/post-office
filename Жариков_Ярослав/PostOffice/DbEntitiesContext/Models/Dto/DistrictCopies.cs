namespace DbEntitiesContext.Models.Dto;

// DTO: результат запроса 5 (процедура DistrictWithMaxCopies)
// участок с максимальным количеством экземпляров, при ничьей - все такие участки
// record - т.к. поля объекта не планируем менять
public record DistrictCopies(
    int    DistrictNumber,
    string PostmanShortName,
    int    TotalCopies
);
