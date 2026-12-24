using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DbEntitiesContext.Models.Configurations;

// конфигурация для сущности PublicationType - таблица PublicationTypes (скрипт 001):
// класс, реализующий интерфейс IEntityTypeConfiguration
public class PublicationTypeConfiguration : IEntityTypeConfiguration<PublicationType>
{
    void IEntityTypeConfiguration<PublicationType>.Configure(EntityTypeBuilder<PublicationType> builder) {
        // вид издания: газета, журнал
        builder
            .Property(type => type.Name)
            .IsRequired()
            .IsUnicode()
            .HasMaxLength(30);
    } // IEntityTypeConfiguration<PublicationType>.Configure

} // class PublicationTypeConfiguration
