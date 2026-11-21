using System;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using ToyStore.Data;
using ToyStore.Helpers;
using ToyStore.Models;

namespace ToyStore.Views
{
    /// <summary>
    /// Страница списка заказов.
    /// </summary>
    public partial class OrderListPage : Page
    {
        private List<Order> allOrders = new List<Order>();

        /// <summary>
        /// Создаёт страницу и загружает список заказов.
        /// </summary>
        public OrderListPage()
        {
            InitializeComponent();
            DataContext = AppSession.CurrentUser;

            AddButton.Visibility = AppSession.CurrentUser.CanEdit
                ? Visibility.Visible
                : Visibility.Collapsed;

            LoadStatuses();
            LoadOrders();
        }

        /// <summary>
        /// Заполняет фильтр по статусу заказа.
        /// </summary>
        private void LoadStatuses()
        {
            try
            {
                List<Lookup> statuses = LookupRepository.GetOrderStatuses();
                statuses.Insert(0, new Lookup { Id = 0, Title = "Все статусы" });
                StatusComboBox.ItemsSource = statuses;
                StatusComboBox.SelectedIndex = 0;
            }
            catch (Exception exception)
            {
                Dialogs.ShowError("Не удалось загрузить статусы заказов.\n\n" +
                                  "Текст ошибки: " + exception.Message);
            }
        }

        /// <summary>
        /// Загружает заказы из базы данных.
        /// </summary>
        private void LoadOrders()
        {
            try
            {
                allOrders = OrderRepository.GetAll();
            }
            catch (Exception exception)
            {
                allOrders = new List<Order>();
                Dialogs.ShowError("Не удалось загрузить заказы из базы данных.\n\n" +
                                  "Текст ошибки: " + exception.Message);
            }

            ApplyFilters();
        }

        /// <summary>
        /// Пересчитывает список при изменении условий отбора.
        /// </summary>
        /// <param name="sender">Источник события.</param>
        /// <param name="e">Данные события.</param>
        private void Filters_Changed(object sender, EventArgs e)
        {
            if (!IsInitialized)
            {
                return;
            }

            ApplyFilters();
        }

        /// <summary>
        /// Применяет условия отбора к списку заказов.
        /// </summary>
        private void ApplyFilters()
        {
            string query = SearchTextBox.Text.Trim();
            Lookup status = StatusComboBox.SelectedItem as Lookup;
            List<Order> result = new List<Order>();

            foreach (Order order in allOrders)
            {
                if (status != null && status.Id != 0 && order.OrderStatusId != status.Id)
                {
                    continue;
                }

                if (query.Length > 0
                    && !Contains(order.ArticleList, query)
                    && !Contains(order.StatusTitle, query)
                    && !Contains(order.PickupPointAddress, query)
                    && !Contains(order.ClientName, query))
                {
                    continue;
                }

                result.Add(order);
            }

            OrderListBox.ItemsSource = result;
            CountTextBlock.Text = string.Format("Показано заказов: {0} из {1}",
                result.Count, allOrders.Count);
        }

        /// <summary>
        /// Проверяет вхождение подстроки без учёта регистра.
        /// </summary>
        /// <param name="source">Исходный список.</param>
        /// <param name="query">Строка поиска.</param>
        /// <returns>true, если подстрока найдена.</returns>
        private static bool Contains(string source, string query)
        {
            return source != null
                && source.IndexOf(query, StringComparison.CurrentCultureIgnoreCase) >= 0;
        }

        /// <summary>
        /// Открывает форму редактирования заказа по щелчку на строке (только для администратора).
        /// </summary>
        /// <param name="sender">Источник события.</param>
        /// <param name="e">Данные события.</param>
        private void OrderRow_MouseLeftButtonUp(object sender, MouseButtonEventArgs e)
        {
            if (!AppSession.CurrentUser.CanEdit)
            {
                return;
            }

            FrameworkElement row = sender as FrameworkElement;
            Order order = row == null ? null : row.DataContext as Order;

            if (order != null)
            {
                OpenEditor(order);
            }
        }

        /// <summary>
        /// Открывает форму добавления заказа.
        /// </summary>
        /// <param name="sender">Источник события.</param>
        /// <param name="e">Данные события.</param>
        private void AddButton_Click(object sender, RoutedEventArgs e)
        {
            OpenEditor(null);
        }

        /// <summary>
        /// Открывает форму заказа и обновляет список после сохранения.
        /// </summary>
        /// <param name="order">Заказ для редактирования или null для добавления.</param>
        private void OpenEditor(Order order)
        {
            if (OrderEditWindow.IsOpen)
            {
                Dialogs.ShowWarning("Окно редактирования заказа уже открыто.\n\n" +
                                    "Закончите правку текущего заказа и закройте окно.");
                OrderEditWindow.Current.Activate();
                return;
            }

            OrderEditWindow editor = new OrderEditWindow(order);
            editor.Owner = Window.GetWindow(this);

            if (editor.ShowDialog() == true)
            {
                LoadOrders();
            }
        }

        /// <summary>
        /// Удаляет заказ после подтверждения.
        /// </summary>
        /// <param name="sender">Источник события.</param>
        /// <param name="e">Данные события.</param>
        private void DeleteButton_Click(object sender, RoutedEventArgs e)
        {
            e.Handled = true;

            Button button = sender as Button;
            Order order = button == null ? null : button.DataContext as Order;

            if (order == null)
            {
                return;
            }

            if (!Dialogs.Confirm(string.Format(
                    "Удалить заказ № {0}?\n\n" +
                    "Вместе с заказом будет удалён его состав. Действие необратимо.",
                    order.OrderId)))
            {
                return;
            }

            try
            {
                OrderRepository.Delete(order.OrderId);
                Dialogs.ShowInfo("Заказ удалён.");
                LoadOrders();
            }
            catch (Exception exception)
            {
                Dialogs.ShowError("Не удалось удалить заказ.\n\n" +
                                  "Текст ошибки: " + exception.Message);
            }
        }
    }
}
