using DbEntitiesContext.Models.Configurations;
using Microsoft.EntityFrameworkCore;

namespace DbEntitiesContext.Models;

// Вид издания: газета, журнал, ...

// Атрибут задания класса конфигурирования сущности
[EntityTypeConfiguration(typeof(PublicationTypeConfiguration))]
public class PublicationType(int id, string name)
{
    #region Поля сущности, проецируются на столбцы таблицы базы данных
    public int Id { get; set; } = id;

    // Вид издания
    public string Name { get; set; } = name;
    #endregion


    #region Связные, навигационные свойства
    // Одного вида может быть много изданий
    public List<Publication> Publications { get; set; } = [];
    #endregion

    public PublicationType() : this(0, "газета") { }
} // class PublicationType
