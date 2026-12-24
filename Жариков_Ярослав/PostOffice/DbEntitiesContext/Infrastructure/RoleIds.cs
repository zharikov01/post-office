namespace DbEntitiesContext.Infrastructure;

// Идентификаторы ролей из таблицы Roles (скрипт 002 задает их явно).
// Гость - режим приложения, в таблице его нет.
public enum RoleIds: int
{
    Guest = 0,
    Manager = 1,      // заведующий
    Operator = 2,     // оператор
    Postman = 3,      // почтальон
    Subscriber = 4    // подписчик; ее получает и уволенный работник
}
