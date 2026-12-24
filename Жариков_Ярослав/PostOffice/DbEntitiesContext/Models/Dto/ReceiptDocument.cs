namespace DbEntitiesContext.Models.Dto;

// DTO: квитанция целиком - шапка и строки.
// Возвращают ReceiptDetails, ReceiptByNumber, CreateSubscription
// и AddPublicationToReceipt; по ней приложение формирует файл квитанции
// record - т.к. поля объекта не планируем менять
public record ReceiptDocument(
    int               Id,
    string            Number,
    DateOnly          IssueDate,
    string            Subscriber,
    string            Address,
    double            TotalCost,
    List<ReceiptLine> Lines
);
