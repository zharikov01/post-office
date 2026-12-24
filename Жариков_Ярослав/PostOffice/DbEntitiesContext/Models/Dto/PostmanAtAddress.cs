namespace DbEntitiesContext.Models.Dto;

// DTO: результат запроса 2 (процедура PostmanByAddress)
// почтальон, обслуживающий дом по заданному адресу
// record - т.к. поля объекта не планируем менять
public record PostmanAtAddress(
    string Street,
    string Building,
    int    DistrictNumber,
    string PostmanSurname,
    string PostmanName,
    string PostmanPatronymic
);
