using System;
using System.Collections.Generic;
using System.Windows.Controls;
using ToyStore.Data;
using ToyStore.Helpers;
using ToyStore.Models;

namespace ToyStore.Views
{
    public partial class ProductListPage : Page
    {
        private List<Product> allProducts = new List<Product>();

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
                allProducts = ProductRepository.GetAll();
            }
            catch (Exception exception)
            {
                allProducts = new List<Product>();
                Dialogs.ShowError("Не удалось загрузить список товаров из базы данных.\n\n" +
                                  "Проверьте подключение к SQL Server и повторите попытку.\n\n" +
                                  "Текст ошибки: " + exception.Message);
            }

            ProductListBox.ItemsSource = allProducts;
            CountTextBlock.Text = "Всего товаров: " + allProducts.Count;
        }
    }
}
