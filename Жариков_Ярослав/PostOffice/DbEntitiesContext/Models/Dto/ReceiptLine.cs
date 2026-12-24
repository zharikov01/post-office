namespace DbEntitiesContext.Models.Dto;

// DTO: строка квитанции (процедура ReceiptDetails, второй результат)
// что выписано, с какой даты, на какой срок, сколько стоит
// record - т.к. поля объекта не планируем менять
public record ReceiptLine(
    string   PubIndex,
    string   Title,
    string   PublicationType,
    DateOnly StartDate,
    int      Duration,
    int      Copies,
    double   Price,
    double   Cost
);
