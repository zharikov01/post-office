namespace DbEntitiesContext.Models.Dto;

// DTO: Data transfer object для представления ViewSubscribers
// подписчики с адресом, участком и почтальоном
// record - т.к. поля объекта не планируем менять
public record ViewSubscriber(
    int    Id,
    int    PersonId,
    int    HouseId,
    int    DistrictId,
    int    PostmanId,
    string SubscriberSurname,
    string SubscriberName,
    string SubscriberPatronymic,
    string Passport,
    string Street,
    string Building,
    int    Flat,                              // 0 - частный дом
    string Address,                           // ул. Артема, д. 10, кв. 12
    int    DistrictNumber,
    string PostmanSurname,
    string PostmanShortName
);
