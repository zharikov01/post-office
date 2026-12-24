using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DbEntitiesContext.Models.Configurations;

// конфигурация для сущности User - таблица Users (скрипт 001):
// класс, реализующий интерфейс IEntityTypeConfiguration
public class UserConfiguration : IEntityTypeConfiguration<User>
{
    void IEntityTypeConfiguration<User>.Configure(EntityTypeBuilder<User> builder) {
        builder
            .Property(user => user.Login)
            .IsRequired()
            .IsUnicode()
            .HasMaxLength(50);

        // хеш пароля, сам пароль не хранится
        builder
            .Property(user => user.PasswordHash)
            .IsRequired()
            .IsUnicode()
            .HasMaxLength(256);

        // Настройка отношений между сущностями:
        // отношение "один к одному" с личными данными
        builder
            .HasOne(user => user.Person)
            .WithOne(person => person.User)
            .HasForeignKey<User>(user => user.PersonId);

        // Много учетных записей с одной ролью
        builder
            .HasOne(user => user.Role)
            .WithMany(role => role.Users)
            .HasForeignKey(user => user.RoleId);

        // Триггер таблицы: нельзя сменить роль почтальону, пока за ним
        // закреплены участки
        builder
            .ToTable(table => table.HasTrigger("onUpdateUsers"));
    } // IEntityTypeConfiguration<User>.Configure

} // class UserConfiguration
