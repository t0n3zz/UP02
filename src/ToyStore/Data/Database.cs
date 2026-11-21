using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Diagnostics;

namespace ToyStore.Data
{
    /// <summary>
    /// Выполнение SQL-запросов к базе данных средствами ADO.NET.
    /// </summary>
    public static class Database
    {
        /// <summary>
        /// Строка подключения из файла конфигурации приложения.
        /// </summary>
        public static string ConnectionString
        {
            get { return ConfigurationManager.ConnectionStrings["ToyStore"].ConnectionString; }
        }

        /// <summary>
        /// Создаёт команду и добавляет параметры, переданные парами «имя, значение».
        /// </summary>
        /// <param name="connection">Открытое подключение к базе данных.</param>
        /// <param name="sql">Текст SQL-запроса.</param>
        /// <param name="parameters">Параметры запроса парами «имя, значение».</param>
        /// <returns>Команда с параметрами.</returns>
        private static SqlCommand CreateCommand(SqlConnection connection, string sql, object[] parameters)
        {
            Debug.Assert(parameters == null || parameters.Length % 2 == 0,
                "Параметры запроса передаются парами «имя, значение».");
            Debug.WriteLine("SQL: " + sql.Trim());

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

        /// <summary>
        /// Выполняет запрос и преобразует каждую строку результата в объект.
        /// </summary>
        /// <typeparam name="T">Тип объектов результата.</typeparam>
        /// <param name="sql">Текст SQL-запроса.</param>
        /// <param name="map">Функция преобразования строки результата в объект.</param>
        /// <param name="parameters">Параметры запроса парами «имя, значение».</param>
        /// <returns>Список объектов.</returns>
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

        /// <summary>
        /// Выполняет команду, не возвращающую набор данных.
        /// </summary>
        /// <param name="sql">Текст SQL-запроса.</param>
        /// <param name="parameters">Параметры запроса парами «имя, значение».</param>
        /// <returns>Количество затронутых строк.</returns>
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

        /// <summary>
        /// Выполняет запрос и возвращает первое значение результата.
        /// </summary>
        /// <param name="sql">Текст SQL-запроса.</param>
        /// <param name="parameters">Параметры запроса парами «имя, значение».</param>
        /// <returns>Первое значение первой строки результата.</returns>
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

        /// <summary>
        /// Проверяет доступность базы данных пробным подключением.
        /// </summary>
        public static void EnsureAvailable()
        {
            using (SqlConnection connection = new SqlConnection(ConnectionString))
            {
                connection.Open();
            }
        }

        /// <summary>
        /// Читает строковое значение столбца с учётом NULL.
        /// </summary>
        /// <param name="reader">Читатель результата запроса.</param>
        /// <param name="index">Номер столбца.</param>
        /// <returns>Строка или null.</returns>
        public static string GetString(SqlDataReader reader, int index)
        {
            return reader.IsDBNull(index) ? null : reader.GetString(index);
        }

        /// <summary>
        /// Читает целое значение столбца с учётом NULL.
        /// </summary>
        /// <param name="reader">Читатель результата запроса.</param>
        /// <param name="index">Номер столбца.</param>
        /// <returns>Число или null.</returns>
        public static int? GetNullableInt(SqlDataReader reader, int index)
        {
            return reader.IsDBNull(index) ? (int?)null : reader.GetInt32(index);
        }

        /// <summary>
        /// Читает дату из столбца с учётом NULL.
        /// </summary>
        /// <param name="reader">Читатель результата запроса.</param>
        /// <param name="index">Номер столбца.</param>
        /// <returns>Дата или null.</returns>
        public static DateTime? GetNullableDate(SqlDataReader reader, int index)
        {
            return reader.IsDBNull(index) ? (DateTime?)null : reader.GetDateTime(index);
        }
    }
}
