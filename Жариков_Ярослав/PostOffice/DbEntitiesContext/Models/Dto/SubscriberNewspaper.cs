namespace DbEntitiesContext.Models.Dto;

// DTO: результат запроса 3 (процедура NewspapersBySubscriber)
// газеты, которые выписывает гражданин; паспорт и адрес различают тезок
// record - т.к. поля объекта не планируем менять
public record SubscriberNewspaper(
    string   SubscriberSurname,
    string   SubscriberName,
    string   SubscriberPatronymic,
    string   Passport,
    string   Address,
    string   PubIndex,
    string   Title,
    DateOnly StartDate,
    int      Duration,
    int      Copies
);
