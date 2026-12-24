using System.Security.Cryptography;
using System.Text;

namespace DbEntitiesContext.Infrastructure;

// Хеш пароля для таблицы Users: в базу передается готовый хеш,
// сам пароль не хранится и на сервер не уходит.
public static class PasswordHasher
{
    // SHA-256 от пароля в UTF-8, 64 шестнадцатеричных символа
    public static string Hash(string password) =>
        Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(password)));


    // Совпадает ли пароль с сохраненным хешем
    public static bool Verify(string password, string passwordHash) =>
        Hash(password) == passwordHash;
} // class PasswordHasher
