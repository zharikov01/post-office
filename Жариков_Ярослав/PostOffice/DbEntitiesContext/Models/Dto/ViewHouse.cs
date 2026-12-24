namespace DbEntitiesContext.Models.Dto;

// DTO: Data transfer object для представления ViewHouses
// дома с улицей, участком и почтальоном
// record - т.к. поля объекта не планируем менять
public record ViewHouse(
    int    Id,
    int    StreetId,
    int    DistrictId,
    int    PostmanId,
    string Street,
    string Building,                          // номер дома
    int    DistrictNumber,
    string PostmanSurname,
    string PostmanName,
    string PostmanPatronymic,
    string PostmanShortName
);
