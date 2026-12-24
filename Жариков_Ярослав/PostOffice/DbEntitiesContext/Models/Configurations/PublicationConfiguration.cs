using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DbEntitiesContext.Models.Configurations;

// конфигурация для сущности Publication - таблица Publications (скрипт 001):
// класс, реализующий интерфейс IEntityTypeConfiguration
public class PublicationConfiguration : IEntityTypeConfiguration<Publication>
{
    void IEntityTypeConfiguration<Publication>.Configure(EntityTypeBuilder<Publication> builder) {
        // Ограничение: цена положительная
        builder
            .ToTable(table => table.HasCheckConstraint("CK_Publications_Price", "Price > 0"));

        // Триггер таблицы: цену издания изменить нельзя
        builder
            .ToTable(table => table.HasTrigger("onUpdatePublications"));

        builder
            .Property(publication => publication.PubIndex)
            .IsRequired()
            .IsUnicode()
            .HasMaxLength(12);

        builder
            .Property(publication => publication.Title)
            .IsRequired()
            .IsUnicode()
            .HasMaxLength(80);

        // цена за 1 месяц за 1 экземпляр, double проецируется на float
        builder
            .Property(publication => publication.Price)
            .IsRequired();

        // Настройка отношений между сущностями:
        // одного вида много изданий
        builder
            .HasOne(publication => publication.PublicationType)
            .WithMany(type => type.Publications)
            .HasForeignKey(publication => publication.PublicationTypeId);
    } // IEntityTypeConfiguration<Publication>.Configure

} // class PublicationConfiguration
