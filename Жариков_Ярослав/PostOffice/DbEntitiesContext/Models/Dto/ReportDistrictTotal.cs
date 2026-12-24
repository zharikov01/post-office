namespace DbEntitiesContext.Models.Dto;

// DTO: отчет о доставке, часть 3 (процедура DeliveryReport)
// по каждому участку: количество различных изданий
// record - т.к. поля объекта не планируем менять
public record ReportDistrictTotal(
    int    DistrictNumber,
    string PostmanShortName,
    int    TotalPublications
);
