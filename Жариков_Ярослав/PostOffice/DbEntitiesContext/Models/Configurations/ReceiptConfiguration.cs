using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DbEntitiesContext.Models.Configurations;

// конфигурация для сущности Receipt - таблица Receipts (скрипт 001):
// класс, реализующий интерфейс IEntityTypeConfiguration
public class ReceiptConfiguration : IEntityTypeConfiguration<Receipt>
{
    void IEntityTypeConfiguration<Receipt>.Configure(EntityTypeBuilder<Receipt> builder) {
        builder
            .Property(receipt => receipt.IssueDate)
            .IsRequired();

        // Номер квитанции П-<год выдачи>-<Id> - вычисляемый столбец,
        // формула как в скрипте 001
        builder
            .Property(receipt => receipt.Number)
            .HasComputedColumnSql(
                "'П-' + convert(nvarchar(4), year(IssueDate)) + '-' + convert(nvarchar(10), Id)"
            );

        // Настройка отношений между сущностями:
        // у подписчика много квитанций
        builder
            .HasOne(receipt => receipt.Subscriber)
            .WithMany(subscriber => subscriber.Receipts)
            .HasForeignKey(receipt => receipt.SubscriberId);
    } // IEntityTypeConfiguration<Receipt>.Configure

} // class ReceiptConfiguration
