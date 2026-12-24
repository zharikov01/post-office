using Microsoft.Data.SqlClient;

namespace DbEntitiesContext.Infrastructure;

// Вспомогательные методы для приложения
public static class Utils
{
    // Текст ошибки для пользователя: первое сообщение сервера.
    // При откате в триггере за ошибкой идет служебная 3609
    // "Транзакция завершилась в триггере", ее не показываем
    public static string ErrorMessage(Exception ex) {
        // ошибка сервера при вызове процедуры через ADO.NET
        if (ex is SqlException sqlException) {
            return sqlException.Errors[0].Message;
        } // if

        // ошибка сервера при сохранении изменений через EF Core:
        // исключение DbUpdateException, внутри него - SqlException
        if (ex.InnerException is SqlException innerSqlException) {
            return innerSqlException.Errors[0].Message;
        } // if

        return ex.Message;
    } // ErrorMessage

} // class Utils
