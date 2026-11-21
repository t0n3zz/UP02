using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;
using System.Windows;
using ToyStore.Data;
using ToyStore.Helpers;
using ToyStore.Models;

namespace ToyStore.Views
{
    /// <summary>
    /// Окно добавления и редактирования заказа.
    /// </summary>
    public partial class OrderEditWindow : Window
    {
        /// <summary>
        /// Открытое окно редактирования заказа или null.
        /// </summary>
        public static OrderEditWindow Current { get; private set; }

        /// <summary>
        /// Открыто ли сейчас окно редактирования заказа.
        /// </summary>
        public static bool IsOpen
        {
            get { return Current != null; }
        }

        private readonly Order editedOrder;
        private readonly bool isNewOrder;

        /// <summary>
        /// Создаёт окно и заполняет поля данными заказа.
        /// </summary>
        /// <param name="order">Редактируемый заказ или null для добавления нового.</param>
        public OrderEditWindow(Order order)
        {
            InitializeComponent();

            Current = this;
            isNewOrder = order == null;
            editedOrder = order;

            LoadLookups();

            if (isNewOrder)
            {
                PrepareForNewOrder();
            }
            else
            {
                FillFrom(order);
            }
        }

        /// <summary>
        /// Сбрасывает ссылку на открытое окно при его закрытии.
        /// </summary>
        /// <param name="e">Данные события.</param>
        protected override void OnClosed(EventArgs e)
        {
            Current = null;
            base.OnClosed(e);
        }

        /// <summary>
        /// Заполняет списки статусов и пунктов выдачи.
        /// </summary>
        private void LoadLookups()
        {
            try
            {
                StatusComboBox.ItemsSource = LookupRepository.GetOrderStatuses();
                PickupPointComboBox.ItemsSource = LookupRepository.GetPickupPoints();

                List<Lookup> clients = new List<Lookup>();
                clients.Add(new Lookup { Id = 0, Title = "— не указан —" });

                foreach (User client in UserRepository.GetClients())
                {
                    clients.Add(new Lookup { Id = client.UserId, Title = client.FullName });
                }

                ClientComboBox.ItemsSource = clients;
            }
            catch (Exception exception)
            {
                Dialogs.ShowError("Не удалось загрузить справочники заказа.\n\n" +
                                  "Текст ошибки: " + exception.Message);
            }
        }

        /// <summary>
        /// Готовит форму к добавлению нового заказа.
        /// </summary>
        private void PrepareForNewOrder()
        {
            Title = "МирИгрушек — добавление заказа";
            HeaderTextBlock.Text = "Добавление заказа";

            IdPanel.Visibility = Visibility.Collapsed;
            StatusComboBox.SelectedIndex = 0;
            PickupPointComboBox.SelectedIndex = 0;
            ClientComboBox.SelectedIndex = 0;
            OrderDatePicker.SelectedDate = DateTime.Today;
            DeliveryDatePicker.SelectedDate = DateTime.Today.AddDays(7);
        }

        /// <summary>
        /// Заполняет поля формы данными заказа.
        /// </summary>
        /// <param name="order">Редактируемый заказ.</param>
        private void FillFrom(Order order)
        {
            Title = "МирИгрушек — редактирование заказа";
            HeaderTextBlock.Text = "Редактирование заказа";

            IdTextBox.Text = order.OrderId.ToString(CultureInfo.CurrentCulture);
            ArticleTextBox.Text = order.ArticleList;
            OrderDatePicker.SelectedDate = order.OrderDate;
            DeliveryDatePicker.SelectedDate = order.DeliveryDate;

            SelectLookup(StatusComboBox, order.OrderStatusId);
            SelectLookup(PickupPointComboBox, order.PickupPointId);
            SelectLookup(ClientComboBox, order.UserId.HasValue ? order.UserId.Value : 0);
        }

        /// <summary>
        /// Выбирает в выпадающем списке элемент с указанным идентификатором.
        /// </summary>
        /// <param name="box">Выпадающий список.</param>
        /// <param name="id">Идентификатор элемента.</param>
        private static void SelectLookup(System.Windows.Controls.ComboBox box, int id)
        {
            List<Lookup> items = box.ItemsSource as List<Lookup>;

            if (items == null)
            {
                return;
            }

            foreach (Lookup item in items)
            {
                if (item.Id == id)
                {
                    box.SelectedItem = item;
                    return;
                }
            }
        }

        /// <summary>
        /// Закрывает окно без сохранения.
        /// </summary>
        /// <param name="sender">Источник события.</param>
        /// <param name="e">Данные события.</param>
        private void CancelButton_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
        }

        /// <summary>
        /// Проверяет данные и сохраняет заказ в базе данных.
        /// </summary>
        /// <param name="sender">Источник события.</param>
        /// <param name="e">Данные события.</param>
        private void SaveButton_Click(object sender, RoutedEventArgs e)
        {
            List<OrderItem> items;
            string problems = Validate(out items);

            if (problems != null)
            {
                Dialogs.ShowWarning("Данные заполнены неверно:\n\n" + problems +
                                    "\nИсправьте перечисленные поля и нажмите «Сохранить» ещё раз.");
                return;
            }

            try
            {
                Order order = new Order
                {
                    OrderId = isNewOrder ? OrderRepository.GetNextId() : editedOrder.OrderId,
                    OrderDate = OrderDatePicker.SelectedDate.Value,
                    DeliveryDate = DeliveryDatePicker.SelectedDate,
                    PickupPointId = ((Lookup)PickupPointComboBox.SelectedItem).Id,
                    OrderStatusId = ((Lookup)StatusComboBox.SelectedItem).Id,
                    ReceiveCode = isNewOrder
                        ? OrderRepository.GetNextReceiveCode()
                        : editedOrder.ReceiveCode
                };

                int clientId = ((Lookup)ClientComboBox.SelectedItem).Id;
                order.UserId = clientId == 0 ? (int?)null : clientId;

                if (isNewOrder)
                {
                    OrderRepository.Insert(order);
                }
                else
                {
                    OrderRepository.Update(order);
                }

                OrderRepository.ReplaceItems(order.OrderId, items);

                Dialogs.ShowInfo(isNewOrder ? "Заказ добавлен." : "Изменения сохранены.");
                DialogResult = true;
            }
            catch (Exception exception)
            {
                Dialogs.ShowError("Не удалось сохранить заказ.\n\n" +
                                  "Текст ошибки: " + exception.Message);
            }
        }

        /// <summary>
        /// Проверяет поля формы и собирает состав заказа по введённым артикулам.
        /// </summary>
        /// <param name="items">Собранный состав заказа.</param>
        /// <returns>Перечень ошибок или null, если данные корректны.</returns>
        private string Validate(out List<OrderItem> items)
        {
            StringBuilder problems = new StringBuilder();
            items = new List<OrderItem>();

            if (StatusComboBox.SelectedItem == null)
            {
                problems.AppendLine("• не выбран статус заказа;");
            }

            if (PickupPointComboBox.SelectedItem == null)
            {
                problems.AppendLine("• не выбран адрес пункта выдачи;");
            }

            if (ClientComboBox.SelectedItem == null)
            {
                problems.AppendLine("• не выбран клиент;");
            }

            if (!OrderDatePicker.SelectedDate.HasValue)
            {
                problems.AppendLine("• не указана дата заказа;");
            }

            if (OrderDatePicker.SelectedDate.HasValue
                && DeliveryDatePicker.SelectedDate.HasValue
                && DeliveryDatePicker.SelectedDate.Value < OrderDatePicker.SelectedDate.Value)
            {
                problems.AppendLine("• дата выдачи раньше даты заказа;");
            }

            string[] articles = ArticleTextBox.Text.Split(
                new[] { ',', ';' }, StringSplitOptions.RemoveEmptyEntries);

            if (articles.Length == 0)
            {
                problems.AppendLine("• не указан ни один артикул товара;");
            }

            List<int> added = new List<int>();

            foreach (string rawArticle in articles)
            {
                string article = rawArticle.Trim();

                if (article.Length == 0)
                {
                    continue;
                }

                Product product;

                try
                {
                    product = ProductRepository.GetByArticle(article);
                }
                catch (Exception exception)
                {
                    problems.AppendLine("• не удалось проверить артикул «" + article +
                                        "»: " + exception.Message + ";");
                    continue;
                }

                if (product == null)
                {
                    problems.AppendLine("• товара с артикулом «" + article + "» нет в базе данных;");
                    continue;
                }

                if (added.Contains(product.ProductId))
                {
                    problems.AppendLine("• артикул «" + article + "» указан дважды;");
                    continue;
                }

                added.Add(product.ProductId);
                items.Add(new OrderItem
                {
                    ProductId = product.ProductId,
                    Article = product.Article,
                    ProductTitle = product.Title,
                    Quantity = FindExistingQuantity(product.ProductId)
                });
            }

            return problems.Length == 0 ? null : problems.ToString();
        }

        /// <summary>
        /// Возвращает прежнее количество товара в редактируемом заказе или 1 для нового товара.
        /// </summary>
        /// <param name="productId">Идентификатор товара.</param>
        /// <returns>Количество товара.</returns>
        private int FindExistingQuantity(int productId)
        {
            if (editedOrder == null)
            {
                return 1;
            }

            foreach (OrderItem item in editedOrder.Items)
            {
                if (item.ProductId == productId)
                {
                    return item.Quantity;
                }
            }

            return 1;
        }
    }
}
