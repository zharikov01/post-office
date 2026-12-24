using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DbEntitiesContext.Models.Configurations;

// конфигурация для сущности Employee - таблица Employees (скрипт 001):
// класс, реализующий интерфейс IEntityTypeConfiguration
public class EmployeeConfiguration : IEntityTypeConfiguration<Employee>
{
    void IEntityTypeConfiguration<Employee>.Configure(EntityTypeBuilder<Employee> builder) {
        // Ограничение: дата увольнения не раньше даты приема
        builder
            .ToTable(table => table.HasCheckConstraint("CK_Employees_FireDate", "FireDate is null or FireDate >= HireDate"));

        // Триггер таблицы: нельзя уволить работника, пока за ним закреплены участки
        builder
            .ToTable(table => table.HasTrigger("onUpdateEmployees"));

        // Настройка отношений между сущностями
        // Отношение "один к одному" с личными данными
        builder
            .HasOne(employee => employee.Person)
            .WithOne(person => person.Employee)
            .HasForeignKey<Employee>(employee => employee.PersonId);
    } // IEntityTypeConfiguration<Employee>.Configure

} // class EmployeeConfiguration
