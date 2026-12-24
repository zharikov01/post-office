using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DbEntitiesContext.Models.Configurations;

// конфигурация для сущности Subscriber - таблица Subscribers (скрипт 001):
// класс, реализующий интерфейс IEntityTypeConfiguration
public class SubscriberConfiguration : IEntityTypeConfiguration<Subscriber>
{
    void IEntityTypeConfiguration<Subscriber>.Configure(EntityTypeBuilder<Subscriber> builder) {
        // Ограничение: номер квартиры не отрицательный, 0 - частный сектор
        builder
            .ToTable(table => table.HasCheckConstraint("CK_Subscribers_Flat", "Flat >= 0"));

        // Настройка отношений между сущностями
        // Отношение "один к одному" с личными данными
        builder
            .HasOne(subscriber => subscriber.Person)
            .WithOne(person => person.Subscriber)
            .HasForeignKey<Subscriber>(subscriber => subscriber.PersonId);

        // В доме много подписчиков
        builder
            .HasOne(subscriber => subscriber.House)
            .WithMany(house => house.Subscribers)
            .HasForeignKey(subscriber => subscriber.HouseId);
    } // IEntityTypeConfiguration<Subscriber>.Configure

} // class SubscriberConfiguration
