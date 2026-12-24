namespace DbEntitiesContext.Models.Dto;

// DTO: справка (процедура SubscriptionsInquiry)
// подписчики, газеты и журналы по подпискам, оформленным в текущем году
// record - т.к. поля объекта не планируем менять
public record Inquiry(
    int TotalSubscribers,
    int TotalNewspapers,
    int TotalMagazines
);
