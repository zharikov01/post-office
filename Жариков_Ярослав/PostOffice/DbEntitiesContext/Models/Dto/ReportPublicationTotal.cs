namespace DbEntitiesContext.Models.Dto;

// DTO: отчет о доставке, часть 2 (процедура DeliveryReport)
// по каждому изданию на участке: средний срок и сумма экземпляров
// record - т.к. поля объекта не планируем менять
public record ReportPublicationTotal(
    int     DistrictNumber,
    string  PubIndex,
    string  Title,
    decimal AvgDuration,
    int     TotalCopies
);
