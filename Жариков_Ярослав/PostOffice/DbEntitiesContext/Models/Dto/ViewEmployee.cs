namespace DbEntitiesContext.Models.Dto;

// DTO: Data transfer object для представления ViewEmployees
// работники с ФИО, инициалами и ролью
// record - т.к. поля объекта не планируем менять
public record ViewEmployee(
    int       Id,
    int       PersonId,
    int       RoleId,
    string    EmployeeSurname,
    string    EmployeeName,
    string    EmployeePatronymic,
    string    EmployeeShortName,              // Карелин Д.И.
    string    Passport,
    string    RoleName,
    DateOnly  HireDate,                       // дата приема
    DateOnly? FireDate                        // дата увольнения, null - работает
);
