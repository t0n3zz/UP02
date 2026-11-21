using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;

namespace ToyStore.Data
{
    /// <summary>
    /// Single entry point to SQL Server. Plain ADO.NET, no external packages:
    /// System.Data.SqlClient ships with the .NET Framework itself.
    /// </summary>
    public static class Database
    {
        public static string ConnectionString
        {
            get { return ConfigurationManager.ConnectionStrings["ToyStore"].ConnectionString; }
        }

        private static SqlCommand CreateCommand(SqlConnection connection, string sql, object[] parameters)
        {
            SqlCommand command = new SqlCommand(sql, connection);

            if (parameters != null)
            {
                for (int i = 0; i < parameters.Length; i += 2)
                {
                    string name = (string)parameters[i];
                    object value = parameters[i + 1];
                    command.Parameters.AddWithValue(name, value ?? DBNull.Value);
                }
            }

            return command;
        }

        /// <summary>Runs a query and maps every row with <paramref name="map"/>.</summary>
        public static System.Collections.Generic.List<T> Query<T>(
            string sql, Func<SqlDataReader, T> map, params object[] parameters)
        {
            System.Collections.Generic.List<T> result = new System.Collections.Generic.List<T>();

            using (SqlConnection connection = new SqlConnection(ConnectionString))
            {
                connection.Open();
                using (SqlCommand command = CreateCommand(connection, sql, parameters))
                using (SqlDataReader reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        result.Add(map(reader));
                    }
                }
            }

            return result;
        }

        /// <summary>Runs INSERT/UPDATE/DELETE and returns the number of affected rows.</summary>
        public static int Execute(string sql, params object[] parameters)
        {
            using (SqlConnection connection = new SqlConnection(ConnectionString))
            {
                connection.Open();
                using (SqlCommand command = CreateCommand(connection, sql, parameters))
                {
                    return command.ExecuteNonQuery();
                }
            }
        }

        /// <summary>Runs a query returning a single value.</summary>
        public static object Scalar(string sql, params object[] parameters)
        {
            using (SqlConnection connection = new SqlConnection(ConnectionString))
            {
                connection.Open();
                using (SqlCommand command = CreateCommand(connection, sql, parameters))
                {
                    return command.ExecuteScalar();
                }
            }
        }

        /// <summary>Verifies that the database is reachable before the main window opens.</summary>
        public static void EnsureAvailable()
        {
            using (SqlConnection connection = new SqlConnection(ConnectionString))
            {
                connection.Open();
            }
        }

        public static string GetString(SqlDataReader reader, int index)
        {
            return reader.IsDBNull(index) ? null : reader.GetString(index);
        }

        public static int? GetNullableInt(SqlDataReader reader, int index)
        {
            return reader.IsDBNull(index) ? (int?)null : reader.GetInt32(index);
        }

        public static DateTime? GetNullableDate(SqlDataReader reader, int index)
        {
            return reader.IsDBNull(index) ? (DateTime?)null : reader.GetDateTime(index);
        }
    }
}
