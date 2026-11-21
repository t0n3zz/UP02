using System.Collections.Generic;
using System.Data.SqlClient;
using ToyStore.Models;

namespace ToyStore.Data
{
    public static class UserRepository
    {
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

        /// <summary>Returns the user with these credentials, or null when they do not match.</summary>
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
