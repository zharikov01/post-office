using DbEntitiesContext.Models.Configurations;
using Microsoft.EntityFrameworkCore;

namespace DbEntitiesContext.Models;

// Человек в любой роли: работник, подписчик, пользователь программы.
// Личные данные общие, поэтому почтальон может быть и подписчиком

// Атрибут задания класса конфигурирования сущности
[EntityTypeConfiguration(typeof(PersonConfiguration))]
public class Person(int id, string surname, string name, string patronymic, string passport)
{
    #region Поля сущности, проецируются на столбцы таблицы базы данных
    public int Id { get; set; } = id;

    // Фамилия
    public string Surname { get; set; } = surname;

    // Имя
    public string Name { get; set; } = name;

    // Отчество, пустая строка, если отчества нет
    public string Patronymic { get; set; } = patronymic;

    // Серия и номер паспорта, различает полных тезок
    public string Passport { get; set; } = passport;
    #endregion


    #region Связные, навигационные свойства
    // Отношения "один к одному": человек может быть работником, подписчиком
    // и пользователем программы. Внешний ключ хранят зависимые стороны,
    // поэтому здесь ссылки могут быть пустыми
    public Employee? Employee { get; set; }
    public Subscriber? Subscriber { get; set; }
    public User? User { get; set; }
    #endregion


    #region Вычисляемые свойства, в таблице их нет
    // Фамилия и инициалы, например Карелин Д.И.;
    // при пустом отчестве второй инициал не выводится
    public string ShortName => Surname +
        (Name == "" ? "" : $" {Name[0]}.") +
        (Patronymic == "" ? "" : $"{Patronymic[0]}.");

    // ФИО и паспорт для списков выбора, например в окне приема на работу:
    // паспорт различает полных тезок
    public string FullNamePassport => Surname + " " + Name +
        (Patronymic == "" ? "" : $" {Patronymic}") + $", паспорт {Passport}";
    #endregion

    public Person() : this(0, "Безымянный", "Без имени", "", "0000 000000") { }
} // class Person
