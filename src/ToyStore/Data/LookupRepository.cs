using System.Collections.Generic;
using System.Data.SqlClient;
using ToyStore.Models;

namespace ToyStore.Data
{
    public static class LookupRepository
    {
        private static Lookup Map(SqlDataReader reader)
        {
            return new Lookup { Id = reader.GetInt32(0), Title = reader.GetString(1) };
        }

        private static List<Lookup> Load(string table, string idColumn)
        {
            string sql = string.Format(
                "SELECT {0}, Title FROM dbo.{1} ORDER BY Title", idColumn, table);
            return Database.Query(sql, Map);
        }

        public static List<Lookup> GetCategories()
        {
            return Load("Category", "CategoryId");
        }

        public static List<Lookup> GetSuppliers()
        {
            return Load("Supplier", "SupplierId");
        }

        public static List<Lookup> GetManufacturers()
        {
            return Load("Manufacturer", "ManufacturerId");
        }

        public static List<Lookup> GetUnits()
        {
            return Load("Unit", "UnitId");
        }

        public static List<Lookup> GetOrderStatuses()
        {
            return Load("OrderStatus", "OrderStatusId");
        }

        public static List<Lookup> GetPickupPoints()
        {
            return Database.Query(
                "SELECT PickupPointId, Address FROM dbo.PickupPoint ORDER BY PickupPointId", Map);
        }

        /// <summary>Suppliers for the filter box, with the reset item on top.</summary>
        public static List<Lookup> GetSuppliersWithAll()
        {
            List<Lookup> suppliers = GetSuppliers();
            suppliers.Insert(0, new Lookup { Id = 0, Title = "Все поставщики" });
            return suppliers;
        }
    }
}
