using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DbEntitiesContext.Models.Configurations;

// конфигурация для сущности House - таблица Houses (скрипт 001):
// класс, реализующий интерфейс IEntityTypeConfiguration
public class HouseConfiguration : IEntityTypeConfiguration<House>
{
    void IEntityTypeConfiguration<House>.Configure(EntityTypeBuilder<House> builder) {
        // номер дома: 12, 12А, 5к2
        builder
            .Property(house => house.Building)
            .IsRequired()
            .IsUnicode()
            .HasMaxLength(10);

        // Настройка отношений между сущностями
        // На улице много домов
        builder
            .HasOne(house => house.Street)
            .WithMany(street => street.Houses)
            .HasForeignKey(house => house.StreetId);

        // В участке много домов
        builder
            .HasOne(house => house.District)
            .WithMany(district => district.Houses)
            .HasForeignKey(house => house.DistrictId);
    } // IEntityTypeConfiguration<House>.Configure

} // class HouseConfiguration
