using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DbEntitiesContext.Models.Configurations;

// конфигурация для сущности Street - таблица Streets (скрипт 001):
// класс, реализующий интерфейс IEntityTypeConfiguration
public class StreetConfiguration : IEntityTypeConfiguration<Street>
{
    void IEntityTypeConfiguration<Street>.Configure(EntityTypeBuilder<Street> builder) {
        builder
            .Property(street => street.Name)
            .IsRequired()
            .IsUnicode()
            .HasMaxLength(60);
    } // IEntityTypeConfiguration<Street>.Configure

} // class StreetConfiguration
