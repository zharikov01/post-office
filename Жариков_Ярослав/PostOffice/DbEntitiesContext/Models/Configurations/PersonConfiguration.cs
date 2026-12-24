using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DbEntitiesContext.Models.Configurations;

// конфигурация для сущности Person - таблица People (скрипт 001):
// класс, реализующий интерфейс IEntityTypeConfiguration.
// Отношения "один к одному" с Employee, Subscriber и User настроены
// в классах конфигурирования этих сущностей
public class PersonConfiguration : IEntityTypeConfiguration<Person>
{
    void IEntityTypeConfiguration<Person>.Configure(EntityTypeBuilder<Person> builder) {
        builder
            .Property(person => person.Surname)
            .IsRequired()
            .IsUnicode()
            .HasMaxLength(60);

        builder
            .Property(person => person.Name)
            .IsRequired()
            .IsUnicode()
            .HasMaxLength(50);

        // отчество обязательно, если его нет - пустая строка
        builder
            .Property(person => person.Patronymic)
            .IsRequired()
            .IsUnicode()
            .HasMaxLength(60);

        builder
            .Property(person => person.Passport)
            .IsRequired()
            .IsUnicode()
            .HasMaxLength(15);
    } // IEntityTypeConfiguration<Person>.Configure

} // class PersonConfiguration
