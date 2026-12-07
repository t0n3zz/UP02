using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;

namespace BikeStore.Data
{
    public static class Database
    {
        public static string ConnectionString
        {
            get { return ConfigurationManager.ConnectionStrings["BikeStore"].ConnectionString; }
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
