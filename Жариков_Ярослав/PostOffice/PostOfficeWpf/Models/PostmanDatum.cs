using DbEntitiesContext.Models.Dto;

namespace PostOfficeWpf.Models;

// Данные строки списка увольнения: почтальон и номера его участков
// record - т.к. поля объекта не планируем менять
public record PostmanDatum(
    ViewEmployee Postman,
    List<int> DistrictNumbers
) {
    public string NameWithDistricts => Postman.EmployeeShortName + " · " + Postman.Passport + " · " +
        (DistrictNumbers.Count == 0 ? "без участков" :
            (DistrictNumbers.Count == 1 ? "участок № " : "участки № ") + string.Join(", ", DistrictNumbers));
} // record PostmanDatum
