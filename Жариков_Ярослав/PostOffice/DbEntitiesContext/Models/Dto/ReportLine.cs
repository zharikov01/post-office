namespace DbEntitiesContext.Models.Dto;

// DTO: отчет о доставке, часть 1 (процедура DeliveryReport)
// по каждому участку: почтальон и перечень доставляемых изданий
// record - т.к. поля объекта не планируем менять
public record ReportLine(
    int    DistrictNumber,
    string PostmanShortName,
    string PubIndex,
    string Title,
    string Address,                           // адрес доставки
    int    Duration,
    int    Copies
);
