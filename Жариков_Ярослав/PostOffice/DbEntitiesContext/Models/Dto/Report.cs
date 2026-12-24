namespace DbEntitiesContext.Models.Dto;

// DTO: отчет о доставке целиком - 4 результата процедуры DeliveryReport
// record - т.к. поля объекта не планируем менять
public record Report(
    List<ReportLine>             Lines,
    List<ReportPublicationTotal> PublicationTotals,
    List<ReportDistrictTotal>    DistrictTotals,
    int                          TotalPostmen,
    int                          TotalDistricts,
    int                          TotalPublications
);
