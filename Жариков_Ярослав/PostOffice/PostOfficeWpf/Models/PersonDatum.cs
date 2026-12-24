namespace PostOfficeWpf.Models;

// Данные окна запроса 3: фамилия, имя, отчество гражданина
// record - т.к. поля объекта не планируем менять
public record PersonDatum(
    string Surname,
    string Name,
    string Patronymic                         // пустая строка - нет отчества
) {
    public string FullName => $"{Surname} {Name}" +
        (Patronymic == "" ? "" : $" {Patronymic}");
} // record PersonDatum
