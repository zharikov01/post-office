namespace PostOfficeWpf.Models;

// Данные окна нового издания для каталога
// record - т.к. поля объекта не планируем менять
public record PublicationDatum(
    string PubType,                           // газета, журнал
    string PubIndex,
    string Title,
    double Price                              // цена за месяц за экземпляр
);
