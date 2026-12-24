using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DbEntitiesContext.Models.Configurations;

// конфигурация для сущности Role - таблица Roles (скрипт 001):
// класс, реализующий интерфейс IEntityTypeConfiguration
public class RoleConfiguration : IEntityTypeConfiguration<Role>
{
    void IEntityTypeConfiguration<Role>.Configure(EntityTypeBuilder<Role> builder) {
        // Идентификаторы ролей задаются явно, без автоинкремента (скрипт 001):
        // на них опираются ограничения и процедуры. По соглашению EF Core
        // считал бы Id автоинкрементным и не передавал бы его при добавлении
        builder
            .Property(role => role.Id)
            .ValueGeneratedNever();

        builder
            .Property(role => role.Name)
            .IsRequired()
            .IsUnicode()
            .HasMaxLength(30);
    } // IEntityTypeConfiguration<Role>.Configure

} // class RoleConfiguration
