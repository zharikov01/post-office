namespace PostOfficeWpf.Models;

// Данные окна добавления издания в квитанцию, выданную сегодня:
// номер квитанции и следующее издание
// record - т.к. поля объекта не планируем менять
public record ReceiptAdditionDatum(
    string   ReceiptNumber,                   // П-2026-21
    string   PubIndex,
    DateOnly StartDate,                       // 1-е число месяца
    int      Duration,                        // срок, месяцев
    int      Copies                           // экземпляров
);
