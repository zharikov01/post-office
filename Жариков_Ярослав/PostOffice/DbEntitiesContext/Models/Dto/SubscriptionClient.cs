namespace DbEntitiesContext.Models.Dto;

// Клиент для окна оформления подписки
public record SubscriptionClient(
    int    Id,
    string Surname,
    string Name,
    string Patronymic,
    string Address,
    string Passport
) {
    public string NameAndAddress => $"{Surname} {Name}" +
        (Patronymic == "" ? "" : $" {Patronymic}") + $" · {Passport} · {Address}";
} // record SubscriptionClient
