using System.Collections.Generic;
using System.Data.SqlClient;
using ToyStore.Models;

namespace ToyStore.Data
{
    public static class OrderRepository
    {
        private static Order Map(SqlDataReader reader)
        {
            return new Order
            {
                OrderId = reader.GetInt32(0),
                OrderDate = reader.GetDateTime(1),
                DeliveryDate = Database.GetNullableDate(reader, 2),
                PickupPointId = reader.GetInt32(3),
                UserId = Database.GetNullableInt(reader, 4),
                ReceiveCode = reader.GetInt32(5),
                OrderStatusId = reader.GetInt32(6),
                PickupPointAddress = reader.GetString(7),
                StatusTitle = reader.GetString(8),
                ClientName = Database.GetString(reader, 9)
            };
        }

        private const string SelectSql = @"
SELECT  o.OrderId, o.OrderDate, o.DeliveryDate, o.PickupPointId, o.UserId,
        o.ReceiveCode, o.OrderStatusId, pp.Address, st.Title, u.FullName
FROM    dbo.[Order] AS o
        INNER JOIN dbo.PickupPoint AS pp ON pp.PickupPointId = o.PickupPointId
        INNER JOIN dbo.OrderStatus AS st ON st.OrderStatusId = o.OrderStatusId
        LEFT  JOIN dbo.[User]      AS u  ON u.UserId         = o.UserId";

        /// <summary>All orders together with their contents, in two queries instead of N + 1.</summary>
        public static List<Order> GetAll()
        {
            List<Order> orders = Database.Query(SelectSql + " ORDER BY o.OrderId", Map);

            List<OrderItem> items = Database.Query(@"
SELECT  op.OrderId, op.ProductId, op.Quantity, p.Article, p.Title
FROM    dbo.OrderProduct AS op
        INNER JOIN dbo.Product AS p ON p.ProductId = op.ProductId
ORDER BY op.OrderId, p.Article",
                reader => new OrderItem
                {
                    OrderId = reader.GetInt32(0),
                    ProductId = reader.GetInt32(1),
                    Quantity = reader.GetInt32(2),
                    Article = reader.GetString(3),
                    ProductTitle = reader.GetString(4)
                });

            Dictionary<int, Order> byId = new Dictionary<int, Order>();
            foreach (Order order in orders)
            {
                byId[order.OrderId] = order;
            }

            foreach (OrderItem item in items)
            {
                if (byId.ContainsKey(item.OrderId))
                {
                    byId[item.OrderId].Items.Add(item);
                }
            }

            return orders;
        }

        public static int GetNextId()
        {
            object value = Database.Scalar("SELECT ISNULL(MAX(OrderId), 0) + 1 FROM dbo.[Order]");
            return (int)value;
        }

        public static int GetNextReceiveCode()
        {
            object value = Database.Scalar(
                "SELECT ISNULL(MAX(ReceiveCode), 900) + 1 FROM dbo.[Order]");
            return (int)value;
        }

        public static void Insert(Order order)
        {
            Database.Execute(@"
INSERT INTO dbo.[Order]
    (OrderId, OrderDate, DeliveryDate, PickupPointId, UserId, ReceiveCode, OrderStatusId)
VALUES
    (@id, @orderDate, @deliveryDate, @pickupPointId, @userId, @receiveCode, @statusId)",
                "@id", order.OrderId,
                "@orderDate", order.OrderDate,
                "@deliveryDate", order.DeliveryDate,
                "@pickupPointId", order.PickupPointId,
                "@userId", order.UserId,
                "@receiveCode", order.ReceiveCode,
                "@statusId", order.OrderStatusId);
        }

        public static void Update(Order order)
        {
            Database.Execute(@"
UPDATE  dbo.[Order]
SET     OrderDate     = @orderDate,
        DeliveryDate  = @deliveryDate,
        PickupPointId = @pickupPointId,
        UserId        = @userId,
        OrderStatusId = @statusId
WHERE   OrderId = @id",
                "@id", order.OrderId,
                "@orderDate", order.OrderDate,
                "@deliveryDate", order.DeliveryDate,
                "@pickupPointId", order.PickupPointId,
                "@userId", order.UserId,
                "@statusId", order.OrderStatusId);
        }

        /// <summary>
        /// Rewrites the contents of an order. Quantities already stored for an article
        /// are kept, newly added articles start at one.
        /// </summary>
        public static void ReplaceItems(int orderId, List<OrderItem> items)
        {
            Database.Execute("DELETE FROM dbo.OrderProduct WHERE OrderId = @id", "@id", orderId);

            foreach (OrderItem item in items)
            {
                Database.Execute(
                    "INSERT INTO dbo.OrderProduct (OrderId, ProductId, Quantity) " +
                    "VALUES (@orderId, @productId, @quantity)",
                    "@orderId", orderId,
                    "@productId", item.ProductId,
                    "@quantity", item.Quantity);
            }
        }

        /// <summary>Deletes the order; its contents go with it through ON DELETE CASCADE.</summary>
        public static void Delete(int orderId)
        {
            Database.Execute("DELETE FROM dbo.[Order] WHERE OrderId = @id", "@id", orderId);
        }
    }
}
