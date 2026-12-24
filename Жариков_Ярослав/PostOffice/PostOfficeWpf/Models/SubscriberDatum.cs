namespace PostOfficeWpf.Models;

// Данные окна регистрации клиента: человек, учетная запись и адрес.
public record SubscriberDatum(
    string Surname,
    string Name,
    string Patronymic,
    string Passport,
    string Login,
    string Password,
    string Street,
    string Building,
    int    Flat
);
