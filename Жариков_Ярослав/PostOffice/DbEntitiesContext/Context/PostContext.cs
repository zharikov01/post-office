using DbEntitiesContext.Models;
using Microsoft.EntityFrameworkCore;

namespace DbEntitiesContext.Context;

// Контекст базы данных Post_PE521, описание таблиц, отношений между ними,
// настройки сущностей.
// Базу создают и заполняют скрипты 001-005 и 007, контекст ее не создает
public class PostContext : DbContext
{
    // Строка подключения - одна для EF Core и для ADO.NET (QueriesController).
    // Для именованного экземпляра SQL Server Express - @"Server=.\SQLEXPRESS;"
    public const string ConnectionString =
        @"Server=.\SQLEXPRES;" +
        @"Database=Post_PE521;" +
        @"Integrated Security=True;" +
        @"Encrypt=False;";


    // Таблицы базы данных
    public DbSet<Role> Roles => Set<Role>();
    public DbSet<Person> People => Set<Person>();
    public DbSet<PublicationType> PublicationTypes => Set<PublicationType>();
    public DbSet<Street> Streets => Set<Street>();
    public DbSet<Employee> Employees => Set<Employee>();
    public DbSet<User> Users => Set<User>();
    public DbSet<District> Districts => Set<District>();
    public DbSet<House> Houses => Set<House>();
    public DbSet<Subscriber> Subscribers => Set<Subscriber>();
    public DbSet<Publication> Publications => Set<Publication>();
    public DbSet<Receipt> Receipts => Set<Receipt>();
    public DbSet<Subscription> Subscriptions => Set<Subscription>();


    // конструктор: база уже создана скриптами
    public PostContext() {
    } // PostContext


    // настройка контекста
    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder) {
        base.OnConfiguring(optionsBuilder);

        // строка подключения
        optionsBuilder.UseSqlServer(ConnectionString);
    } // OnConfiguring


    // Настройка таблиц: классы конфигурирования заданы атрибутом
    // [EntityTypeConfiguration] в классах сущностей
    protected override void OnModelCreating(ModelBuilder modelBuilder) {
        base.OnModelCreating(modelBuilder);
    } // OnModelCreating

} // class PostContext
