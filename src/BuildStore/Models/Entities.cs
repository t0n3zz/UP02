using System;
using System.Collections.Generic;

namespace BuildStore.Models
{
    /// <summary>
    /// Роль пользователя системы.
    /// </summary>
    public class Role
    {
        /// <summary>
        /// Идентификатор роли.
        /// </summary>
        public int RoleId { get; set; }
        /// <summary>
        /// Название роли.
        /// </summary>
        public string Title { get; set; }

        /// <summary>
        /// Название роли администратора.
        /// </summary>
        public const string Administrator = "Администратор";
        /// <summary>
        /// Название роли менеджера.
        /// </summary>
        public const string Manager = "Менеджер";
        /// <summary>
        /// Название роли авторизированного клиента.
        /// </summary>
        public const string Client = "Авторизированный клиент";
        /// <summary>
        /// Название роли гостя.
        /// </summary>
        public const string Guest = "Гость";
    }

    /// <summary>
    /// Пользователь системы.
    /// </summary>
    public class User
    {
        /// <summary>
        /// Идентификатор пользователя.
        /// </summary>
        public int UserId { get; set; }
        /// <summary>
        /// Идентификатор роли.
        /// </summary>
        public int RoleId { get; set; }
        /// <summary>
        /// ФИО пользователя.
        /// </summary>
        public string FullName { get; set; }
        /// <summary>
        /// Логин.
        /// </summary>
        public string Login { get; set; }
        /// <summary>
        /// Пароль.
        /// </summary>
        public string Password { get; set; }
        /// <summary>
        /// Название роли.
        /// </summary>
        public string RoleTitle { get; set; }

        /// <summary>
        /// Является ли пользователь администратором.
        /// </summary>
        public bool IsAdministrator
        {
            get { return RoleTitle == Role.Administrator; }
        }

        /// <summary>
        /// Является ли пользователь менеджером.
        /// </summary>
        public bool IsManager
        {
            get { return RoleTitle == Role.Manager; }
        }

        /// <summary>
        /// Доступны ли поиск, сортировка и фильтрация товаров.
        /// </summary>
        public bool CanSearchAndFilter
        {
            get { return IsAdministrator || IsManager; }
        }

        /// <summary>
        /// Доступен ли просмотр заказов.
        /// </summary>
        public bool CanSeeOrders
        {
            get { return IsAdministrator || IsManager; }
        }

        /// <summary>
        /// Доступны ли добавление, редактирование и удаление данных.
        /// </summary>
        public bool CanEdit
        {
            get { return IsAdministrator; }
        }

        /// <summary>
        /// Создаёт пользователя для работы в роли гостя.
        /// </summary>
        /// <returns>Пользователь-гость.</returns>
        public static User CreateGuest()
        {
            return new User { UserId = 0, FullName = "Гость", RoleTitle = Role.Guest };
        }
    }

    /// <summary>
    /// Элемент справочника для выпадающего списка.
    /// </summary>
    public class Lookup
    {
        /// <summary>
        /// Идентификатор записи справочника.
        /// </summary>
        public int Id { get; set; }
        /// <summary>
        /// Отображаемое название.
        /// </summary>
        public string Title { get; set; }

        /// <summary>
        /// Возвращает название для отображения в списке.
        /// </summary>
        /// <returns>Название записи.</returns>
        public override string ToString()
        {
            return Title;
        }
    }

    /// <summary>
    /// Товар.
    /// </summary>
    public class Product
    {
        /// <summary>
        /// Идентификатор товара.
        /// </summary>
        public int ProductId { get; set; }
        /// <summary>
        /// Артикул.
        /// </summary>
        public string Article { get; set; }
        /// <summary>
        /// Наименование товара.
        /// </summary>
        public string Title { get; set; }
        /// <summary>
        /// Описание товара.
        /// </summary>
        public string Description { get; set; }
        /// <summary>
        /// Идентификатор категории.
        /// </summary>
        public int CategoryId { get; set; }
        /// <summary>
        /// Идентификатор поставщика.
        /// </summary>
        public int SupplierId { get; set; }
        /// <summary>
        /// Идентификатор производителя.
        /// </summary>
        public int ManufacturerId { get; set; }
        /// <summary>
        /// Идентификатор единицы измерения.
        /// </summary>
        public int UnitId { get; set; }
        /// <summary>
        /// Цена без скидки.
        /// </summary>
        public decimal Price { get; set; }
        /// <summary>
        /// Действующая скидка, %.
        /// </summary>
        public int Discount { get; set; }
        /// <summary>
        /// Количество на складе.
        /// </summary>
        public int StockQuantity { get; set; }
        /// <summary>
        /// Путь к фото относительно папки приложения.
        /// </summary>
        public string PhotoPath { get; set; }

        /// <summary>
        /// Название категории.
        /// </summary>
        public string CategoryTitle { get; set; }
        /// <summary>
        /// Название поставщика.
        /// </summary>
        public string SupplierTitle { get; set; }
        /// <summary>
        /// Название производителя.
        /// </summary>
        public string ManufacturerTitle { get; set; }
        /// <summary>
        /// Единица измерения.
        /// </summary>
        public string UnitTitle { get; set; }

        /// <summary>
        /// Итоговая цена с учётом скидки.
        /// </summary>
        public decimal FinalPrice
        {
            get { return Math.Round(Price * (100 - Discount) / 100m, 2); }
        }

        /// <summary>
        /// Есть ли у товара скидка.
        /// </summary>
        public bool HasDiscount
        {
            get { return Discount > 0; }
        }

        /// <summary>
        /// Отсутствует ли товар на складе.
        /// </summary>
        public bool IsOutOfStock
        {
            get { return StockQuantity <= 0; }
        }

        /// <summary>
        /// Превышает ли скидка порог подсветки строки из задания.
        /// </summary>
        public bool IsBigDiscount
        {
            get { return Discount > 12; }
        }
    }

    /// <summary>
    /// Позиция заказа: товар и его количество.
    /// </summary>
    public class OrderItem
    {
        /// <summary>
        /// Номер заказа.
        /// </summary>
        public int OrderId { get; set; }
        /// <summary>
        /// Идентификатор товара.
        /// </summary>
        public int ProductId { get; set; }
        /// <summary>
        /// Количество товара.
        /// </summary>
        public int Quantity { get; set; }
        /// <summary>
        /// Артикул товара.
        /// </summary>
        public string Article { get; set; }
        /// <summary>
        /// Наименование товара.
        /// </summary>
        public string ProductTitle { get; set; }
    }

    /// <summary>
    /// Заказ.
    /// </summary>
    public class Order
    {
        /// <summary>
        /// Номер заказа.
        /// </summary>
        public int OrderId { get; set; }
        /// <summary>
        /// Дата заказа.
        /// </summary>
        public DateTime OrderDate { get; set; }
        /// <summary>
        /// Дата выдачи.
        /// </summary>
        public DateTime? DeliveryDate { get; set; }
        /// <summary>
        /// Идентификатор пункта выдачи.
        /// </summary>
        public int PickupPointId { get; set; }
        /// <summary>
        /// Идентификатор клиента или null, если клиент не указан.
        /// </summary>
        public int? UserId { get; set; }
        /// <summary>
        /// Код для получения заказа.
        /// </summary>
        public int ReceiveCode { get; set; }
        /// <summary>
        /// Идентификатор статуса.
        /// </summary>
        public int OrderStatusId { get; set; }

        /// <summary>
        /// Адрес пункта выдачи.
        /// </summary>
        public string PickupPointAddress { get; set; }
        /// <summary>
        /// Название статуса.
        /// </summary>
        public string StatusTitle { get; set; }
        /// <summary>
        /// ФИО клиента.
        /// </summary>
        public string ClientName { get; set; }
        /// <summary>
        /// Состав заказа.
        /// </summary>
        public List<OrderItem> Items { get; set; }

        /// <summary>
        /// Создаёт заказ с пустым составом.
        /// </summary>
        public Order()
        {
            Items = new List<OrderItem>();
        }

        /// <summary>
        /// Артикулы товаров заказа через запятую.
        /// </summary>
        public string ArticleList
        {
            get { return Items.Count == 0 ? string.Empty : string.Join(", ", Items.ConvertAll(i => i.Article)); }
        }
    }
}
