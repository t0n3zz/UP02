using System;
using System.Collections.Generic;

namespace ToyStore.Models
{
    public class Role
    {
        public int RoleId { get; set; }
        public string Title { get; set; }

        public const string Administrator = "Администратор";
        public const string Manager = "Менеджер";
        public const string Client = "Авторизированный клиент";
        public const string Guest = "Гость";
    }

    public class User
    {
        public int UserId { get; set; }
        public int RoleId { get; set; }
        public string FullName { get; set; }
        public string Login { get; set; }
        public string Password { get; set; }
        public string RoleTitle { get; set; }

        public bool IsAdministrator
        {
            get { return RoleTitle == Role.Administrator; }
        }

        public bool IsManager
        {
            get { return RoleTitle == Role.Manager; }
        }

        public bool CanSearchAndFilter
        {
            get { return IsAdministrator || IsManager; }
        }

        public bool CanSeeOrders
        {
            get { return IsAdministrator || IsManager; }
        }

        public bool CanEdit
        {
            get { return IsAdministrator; }
        }

        public static User CreateGuest()
        {
            return new User { UserId = 0, FullName = "Гость", RoleTitle = Role.Guest };
        }
    }

    public class Lookup
    {
        public int Id { get; set; }
        public string Title { get; set; }

        public override string ToString()
        {
            return Title;
        }
    }

    public class Product
    {
        public int ProductId { get; set; }
        public string Article { get; set; }
        public string Title { get; set; }
        public string Description { get; set; }
        public int CategoryId { get; set; }
        public int SupplierId { get; set; }
        public int ManufacturerId { get; set; }
        public int UnitId { get; set; }
        public decimal Price { get; set; }
        public int Discount { get; set; }
        public int StockQuantity { get; set; }
        public string PhotoPath { get; set; }

        public string CategoryTitle { get; set; }
        public string SupplierTitle { get; set; }
        public string ManufacturerTitle { get; set; }
        public string UnitTitle { get; set; }

        /// <summary>Price with the active discount applied.</summary>
        public decimal FinalPrice
        {
            get { return Math.Round(Price * (100 - Discount) / 100m, 2); }
        }

        public bool HasDiscount
        {
            get { return Discount > 0; }
        }

        public bool IsOutOfStock
        {
            get { return StockQuantity <= 0; }
        }

        /// <summary>Threshold from the style guide: rows above it get a separate background.</summary>
        public bool IsBigDiscount
        {
            get { return Discount > 17; }
        }
    }

    public class OrderItem
    {
        public int OrderId { get; set; }
        public int ProductId { get; set; }
        public int Quantity { get; set; }
        public string Article { get; set; }
        public string ProductTitle { get; set; }
    }

    public class Order
    {
        public int OrderId { get; set; }
        public DateTime OrderDate { get; set; }
        public DateTime? DeliveryDate { get; set; }
        public int PickupPointId { get; set; }
        public int? UserId { get; set; }
        public int ReceiveCode { get; set; }
        public int OrderStatusId { get; set; }

        public string PickupPointAddress { get; set; }
        public string StatusTitle { get; set; }
        public string ClientName { get; set; }
        public List<OrderItem> Items { get; set; }

        public Order()
        {
            Items = new List<OrderItem>();
        }

        /// <summary>Order article as shown in the list: articles of every product in it.</summary>
        public string ArticleList
        {
            get { return Items.Count == 0 ? string.Empty : string.Join(", ", Items.ConvertAll(i => i.Article)); }
        }
    }
}
