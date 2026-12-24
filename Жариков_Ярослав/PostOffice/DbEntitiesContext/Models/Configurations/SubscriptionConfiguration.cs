using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DbEntitiesContext.Models.Configurations;

// конфигурация для сущности Subscription - таблица Subscriptions (скрипт 001):
// класс, реализующий интерфейс IEntityTypeConfiguration
public class SubscriptionConfiguration : IEntityTypeConfiguration<Subscription>
{
    void IEntityTypeConfiguration<Subscription>.Configure(EntityTypeBuilder<Subscription> builder) {
        // Ограничения: срок подписки от 1 до 12 месяцев,
        // количество экземпляров положительное, начало - 1-го числа месяца
        builder
            .ToTable(table => table.HasCheckConstraint("CK_Subscriptions_Duration", "Duration between 1 and 12"))
            .ToTable(table => table.HasCheckConstraint("CK_Subscriptions_Copies", "Copies > 0"))
            .ToTable(table => table.HasCheckConstraint("CK_Subscriptions_StartDate", "datepart(day, StartDate) = 1"));

        // Настройка отношений между сущностями
        // В квитанции много строк подписки
        builder
            .HasOne(subscription => subscription.Receipt)
            .WithMany(receipt => receipt.Subscriptions)
            .HasForeignKey(subscription => subscription.ReceiptId);

        // На одно издание много строк подписки
        builder
            .HasOne(subscription => subscription.Publication)
            .WithMany(publication => publication.Subscriptions)
            .HasForeignKey(subscription => subscription.PublicationId);
    } // IEntityTypeConfiguration<Subscription>.Configure

} // class SubscriptionConfiguration
