using System.Collections.Generic;
using System.Data.SqlClient;
using BuildStore.Models;

namespace BuildStore.Data
{
    /// <summary>
    /// Загрузка справочников для выпадающих списков.
    /// </summary>
    public static class LookupRepository
    {
        /// <summary>
        /// Преобразует строку результата в элемент справочника.
        /// </summary>
        /// <param name="reader">Читатель результата запроса.</param>
        /// <returns>Объект, заполненный значениями строки.</returns>
        private static Lookup Map(SqlDataReader reader)
        {
            return new Lookup { Id = reader.GetInt32(0), Title = reader.GetString(1) };
        }

        /// <summary>
        /// Загружает справочник из указанной таблицы, отсортированный по названию.
        /// </summary>
        /// <param name="table">Имя таблицы справочника.</param>
        /// <param name="idColumn">Имя столбца-идентификатора.</param>
        /// <returns>Записи справочника.</returns>
        private static List<Lookup> Load(string table, string idColumn)
        {
            string sql = string.Format(
                "SELECT {0}, Title FROM dbo.{1} ORDER BY Title", idColumn, table);
            return Database.Query(sql, Map);
        }

        /// <summary>
        /// Возвращает категории товаров.
        /// </summary>
        /// <returns>Записи справочника.</returns>
        public static List<Lookup> GetCategories()
        {
            return Load("Category", "CategoryId");
        }

        /// <summary>
        /// Возвращает поставщиков.
        /// </summary>
        /// <returns>Записи справочника.</returns>
        public static List<Lookup> GetSuppliers()
        {
            return Load("Supplier", "SupplierId");
        }

        /// <summary>
        /// Возвращает производителей.
        /// </summary>
        /// <returns>Записи справочника.</returns>
        public static List<Lookup> GetManufacturers()
        {
            return Load("Manufacturer", "ManufacturerId");
        }

        /// <summary>
        /// Возвращает единицы измерения.
        /// </summary>
        /// <returns>Записи справочника.</returns>
        public static List<Lookup> GetUnits()
        {
            return Load("Unit", "UnitId");
        }

        /// <summary>
        /// Возвращает статусы заказа.
        /// </summary>
        /// <returns>Записи справочника.</returns>
        public static List<Lookup> GetOrderStatuses()
        {
            return Load("OrderStatus", "OrderStatusId");
        }

        /// <summary>
        /// Возвращает адреса пунктов выдачи.
        /// </summary>
        /// <returns>Записи справочника.</returns>
        public static List<Lookup> GetPickupPoints()
        {
            return Database.Query(
                "SELECT PickupPointId, Address FROM dbo.PickupPoint ORDER BY PickupPointId", Map);
        }

        /// <summary>
        /// Возвращает производителей с первым пунктом «Все производители» для сброса фильтра.
        /// </summary>
        /// <returns>Записи справочника.</returns>
        public static List<Lookup> GetManufacturersWithAll()
        {
            List<Lookup> manufacturers = GetManufacturers();
            manufacturers.Insert(0, new Lookup { Id = 0, Title = "Все производители" });
            return manufacturers;
        }
    }
}
