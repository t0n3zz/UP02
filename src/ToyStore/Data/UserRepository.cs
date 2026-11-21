using System.Collections.Generic;
using System.Data.SqlClient;
using ToyStore.Models;

namespace ToyStore.Data
{
    /// <summary>
    /// Работа с учётными записями пользователей.
    /// </summary>
    public static class UserRepository
    {
        /// <summary>
        /// Преобразует строку результата в пользователя.
        /// </summary>
        /// <param name="reader">Читатель результата запроса.</param>
        /// <returns>Объект, заполненный значениями строки.</returns>
        private static User Map(SqlDataReader reader)
        {
            return new User
            {
                UserId = reader.GetInt32(0),
                RoleId = reader.GetInt32(1),
                FullName = reader.GetString(2),
                Login = reader.GetString(3),
                Password = reader.GetString(4),
                RoleTitle = reader.GetString(5)
            };
        }

        /// <summary>
        /// Ищет пользователя по логину и паролю.
        /// </summary>
        /// <param name="login">Логин.</param>
        /// <param name="password">Пароль.</param>
        /// <returns>Найденный пользователь или null.</returns>
        public static User Authenticate(string login, string password)
        {
            List<User> found = Database.Query(@"
SELECT  u.UserId, u.RoleId, u.FullName, u.Login, u.Password, r.Title
FROM    dbo.[User] AS u
        INNER JOIN dbo.Role AS r ON r.RoleId = u.RoleId
WHERE   u.Login = @login AND u.Password = @password", Map,
                "@login", login, "@password", password);

            return found.Count == 0 ? null : found[0];
        }

        /// <summary>
        /// Возвращает пользователей с ролью «Авторизированный клиент».
        /// </summary>
        /// <returns>Список клиентов.</returns>
        public static List<User> GetClients()
        {
            return Database.Query(@"
SELECT  u.UserId, u.RoleId, u.FullName, u.Login, u.Password, r.Title
FROM    dbo.[User] AS u
        INNER JOIN dbo.Role AS r ON r.RoleId = u.RoleId
WHERE   r.Title = @role
ORDER BY u.FullName", Map, "@role", Role.Client);
        }
    }
}
