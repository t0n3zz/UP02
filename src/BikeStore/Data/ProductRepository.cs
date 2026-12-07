using System.Collections.Generic;
using System.Data.SqlClient;
using BikeStore.Models;

namespace BikeStore.Data
{
    public static class ProductRepository
    {
        private const string SelectSql = @"
SELECT  p.ProductId, p.Article, p.Title, p.Description,
        p.CategoryId, p.SupplierId, p.ManufacturerId, p.UnitId,
        p.Price, p.Discount, p.StockQuantity, p.PhotoPath,
        c.Title, s.Title, m.Title, u.Title
FROM    dbo.Product AS p
        INNER JOIN dbo.Category     AS c ON c.CategoryId     = p.CategoryId
        INNER JOIN dbo.Supplier     AS s ON s.SupplierId     = p.SupplierId
        INNER JOIN dbo.Manufacturer AS m ON m.ManufacturerId = p.ManufacturerId
        INNER JOIN dbo.Unit         AS u ON u.UnitId         = p.UnitId";

        private static Product Map(SqlDataReader reader)
        {
            return new Product
            {
                ProductId = reader.GetInt32(0),
                Article = reader.GetString(1),
                Title = reader.GetString(2),
                Description = Database.GetString(reader, 3),
                CategoryId = reader.GetInt32(4),
                SupplierId = reader.GetInt32(5),
                ManufacturerId = reader.GetInt32(6),
                UnitId = reader.GetInt32(7),
                Price = reader.GetDecimal(8),
                Discount = reader.GetInt32(9),
                StockQuantity = reader.GetInt32(10),
                PhotoPath = Database.GetString(reader, 11),
                CategoryTitle = reader.GetString(12),
                SupplierTitle = reader.GetString(13),
                ManufacturerTitle = reader.GetString(14),
                UnitTitle = reader.GetString(15)
            };
        }

        public static List<Product> GetAll()
        {
            return Database.Query(SelectSql + " ORDER BY p.ProductId", Map);
        }

        public static Product GetById(int productId)
        {
            List<Product> found = Database.Query(
                SelectSql + " WHERE p.ProductId = @id", Map, "@id", productId);
            return found.Count == 0 ? null : found[0];
        }

        public static Product GetByArticle(string article)
        {
            List<Product> found = Database.Query(
                SelectSql + " WHERE p.Article = @article", Map, "@article", article);
            return found.Count == 0 ? null : found[0];
        }

        // У ProductId нет IDENTITY: следующий номер назначает приложение.
        public static int GetNextId()
        {
            object value = Database.Scalar("SELECT ISNULL(MAX(ProductId), 0) + 1 FROM dbo.Product");
            return (int)value;
        }

        public static bool ArticleExists(string article, int exceptProductId)
        {
            object value = Database.Scalar(
                "SELECT COUNT(*) FROM dbo.Product WHERE Article = @article AND ProductId <> @id",
                "@article", article, "@id", exceptProductId);
            return (int)value > 0;
        }

        public static bool IsUsedInOrders(int productId)
        {
            object value = Database.Scalar(
                "SELECT COUNT(*) FROM dbo.OrderProduct WHERE ProductId = @id", "@id", productId);
            return (int)value > 0;
        }

        public static void Insert(Product product)
        {
            Database.Execute(@"
INSERT INTO dbo.Product
    (ProductId, Article, Title, Description, CategoryId, SupplierId,
     ManufacturerId, UnitId, Price, Discount, StockQuantity, PhotoPath)
VALUES
    (@id, @article, @title, @description, @categoryId, @supplierId,
     @manufacturerId, @unitId, @price, @discount, @stock, @photo)",
                "@id", product.ProductId,
                "@article", product.Article,
                "@title", product.Title,
                "@description", product.Description,
                "@categoryId", product.CategoryId,
                "@supplierId", product.SupplierId,
                "@manufacturerId", product.ManufacturerId,
                "@unitId", product.UnitId,
                "@price", product.Price,
                "@discount", product.Discount,
                "@stock", product.StockQuantity,
                "@photo", product.PhotoPath);
        }

        public static void Update(Product product)
        {
            Database.Execute(@"
UPDATE  dbo.Product
SET     Article        = @article,
        Title          = @title,
        Description    = @description,
        CategoryId     = @categoryId,
        SupplierId     = @supplierId,
        ManufacturerId = @manufacturerId,
        UnitId         = @unitId,
        Price          = @price,
        Discount       = @discount,
        StockQuantity  = @stock,
        PhotoPath      = @photo
WHERE   ProductId = @id",
                "@id", product.ProductId,
                "@article", product.Article,
                "@title", product.Title,
                "@description", product.Description,
                "@categoryId", product.CategoryId,
                "@supplierId", product.SupplierId,
                "@manufacturerId", product.ManufacturerId,
                "@unitId", product.UnitId,
                "@price", product.Price,
                "@discount", product.Discount,
                "@stock", product.StockQuantity,
                "@photo", product.PhotoPath);
        }

        public static void Delete(int productId)
        {
            Database.Execute("DELETE FROM dbo.Product WHERE ProductId = @id", "@id", productId);
        }
    }
}
