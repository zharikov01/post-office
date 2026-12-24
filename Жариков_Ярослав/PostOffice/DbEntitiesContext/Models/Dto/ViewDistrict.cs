namespace DbEntitiesContext.Models.Dto;

// DTO: Data transfer object для представления ViewDistricts
// участки с почтальоном
// record - т.к. поля объекта не планируем менять
public record ViewDistrict(
    int    Id,
    int    PostmanId,
    int    Number,                            // номер участка
    string PostmanSurname,
    string PostmanName,
    string PostmanPatronymic,
    string PostmanShortName
);
