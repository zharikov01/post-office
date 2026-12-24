namespace DbEntitiesContext.Models.Dto;

// DTO: Data transfer object для представлений ViewSubscriptions
// и ViewActiveSubscriptions (у них одинаковые столбцы):
// кто, что, с какой даты, на какой срок, сколько стоит
// record - т.к. поля объекта не планируем менять
public record ViewSubscription(
    int      Id,
    int      ReceiptId,
    int      PublicationId,
    int      SubscriberId,
    int      DistrictId,
    int      PostmanId,
    string   ReceiptNumber,
    DateOnly IssueDate,
    string   SubscriberSurname,
    string   SubscriberName,
    string   SubscriberPatronymic,
    string   Passport,
    string   Address,
    int      DistrictNumber,
    string   PostmanShortName,
    string   PubIndex,
    string   Title,
    string   PublicationType,
    double   Price,
    DateOnly StartDate,                       // дата начала подписки
    int      Duration,                        // срок, месяцев
    DateOnly EndDate,                         // первый день после окончания
    int      Copies,                          // экземпляров
    double   Cost                             // цена * срок * экземпляры
) {
    // последний день подписки - для вывода "по дд.мм.гггг"
    public DateOnly LastDate => EndDate.AddDays(-1);
} // record ViewSubscription
