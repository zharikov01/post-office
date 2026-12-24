using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DbEntitiesContext.Models.Configurations;

// конфигурация для сущности District - таблица Districts (скрипт 001):
// класс, реализующий интерфейс IEntityTypeConfiguration
public class DistrictConfiguration : IEntityTypeConfiguration<District>
{
    void IEntityTypeConfiguration<District>.Configure(EntityTypeBuilder<District> builder) {
        // Ограничение: номер участка положительный
        builder
            .ToTable(table => table.HasCheckConstraint("CK_Districts_NumberPositive", "[Number] > 0"));

        // Триггеры таблицы: участок только работающему почтальону,
        // не больше 5 участков на почтальона
        builder
            .ToTable(table => table.HasTrigger("onInsertDistricts"))
            .ToTable(table => table.HasTrigger("onUpdateDistricts"));

        // Настройка отношений между сущностями:
        // почтальон обслуживает много участков
        builder
            .HasOne(district => district.Postman)
            .WithMany(employee => employee.Districts)
            .HasForeignKey(district => district.PostmanId);
    } // IEntityTypeConfiguration<District>.Configure

} // class DistrictConfiguration
