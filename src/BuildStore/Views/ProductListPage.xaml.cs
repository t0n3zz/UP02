using System;
using System.Collections.Generic;
using System.Windows.Controls;
using BuildStore.Data;
using BuildStore.Helpers;
using BuildStore.Models;

namespace BuildStore.Views
{
    public partial class ProductListPage : Page
    {
        public ProductListPage()
        {
            InitializeComponent();
            DataContext = AppSession.CurrentUser;
            LoadProducts();
        }

        private void LoadProducts()
        {
            try
            {
                ProductListBox.ItemsSource = ProductRepository.GetAll();
            }
            catch (Exception exception)
            {
                ProductListBox.ItemsSource = new List<Product>();
                Dialogs.ShowError("Не удалось загрузить список товаров из базы данных.\n\n" +
                                  "Проверьте подключение к SQL Server и повторите попытку.\n\n" +
                                  "Текст ошибки: " + exception.Message);
            }
        }
    }
}
