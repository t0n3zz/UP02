using System;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using BikeStore.Data;
using BikeStore.Helpers;
using BikeStore.Models;

namespace BikeStore.Views
{
    /// <summary>
    /// Страница списка заказов.
    /// </summary>
    public partial class OrderListPage : Page
    {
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

            LoadOrders();
        }

        /// <summary>
        /// Загружает заказы из базы данных.
        /// </summary>
        private void LoadOrders()
        {
            try
            {
                OrderListBox.ItemsSource = OrderRepository.GetAll();
            }
            catch (Exception exception)
            {
                OrderListBox.ItemsSource = new List<Order>();
                Dialogs.ShowError("Не удалось загрузить заказы из базы данных.\n\n" +
                                  "Текст ошибки: " + exception.Message);
            }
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
