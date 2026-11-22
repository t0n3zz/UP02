using System;
using System.IO;
using System.Windows;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using BuildStore.Helpers;
using BuildStore.Models;

namespace BuildStore.Views
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
            LoadLogo();
            ApplyRole();
            MainFrame.Navigate(new ProductListPage());
        }

        private void LoadLogo()
        {
            string path = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "logo.png");

            if (File.Exists(path))
            {
                BitmapImage logo = new BitmapImage();
                logo.BeginInit();
                logo.CacheOption = BitmapCacheOption.OnLoad;
                logo.UriSource = new Uri(path, UriKind.Absolute);
                logo.EndInit();
                LogoImage.Source = logo;
            }
        }

        private void ApplyRole()
        {
            User user = AppSession.CurrentUser;

            UserNameTextBlock.Text = user.FullName;
            UserRoleTextBlock.Text = user.RoleTitle;
            OrdersButton.Visibility = user.CanSeeOrders ? Visibility.Visible : Visibility.Collapsed;
            SignOutButton.Content = user.RoleTitle == Role.Guest ? "Ко входу" : "Выход";
        }

        private void MainFrame_Navigated(object sender, NavigationEventArgs e)
        {
            BackButton.IsEnabled = MainFrame.CanGoBack;

            System.Windows.Controls.Page page = e.Content as System.Windows.Controls.Page;
            string pageTitle = page == null ? string.Empty : page.Title;

            Title = string.IsNullOrEmpty(pageTitle)
                ? "СтройМатериалы"
                : "СтройМатериалы — " + pageTitle;
        }

        private void BackButton_Click(object sender, RoutedEventArgs e)
        {
            if (MainFrame.CanGoBack)
            {
                MainFrame.GoBack();
            }
        }

        private void ProductsButton_Click(object sender, RoutedEventArgs e)
        {
            MainFrame.Navigate(new ProductListPage());
        }

        private void OrdersButton_Click(object sender, RoutedEventArgs e)
        {
            MainFrame.Navigate(new OrderListPage());
        }

        private void SignOutButton_Click(object sender, RoutedEventArgs e)
        {
            if (!Dialogs.Confirm("Выйти из учётной записи и вернуться к окну входа?"))
            {
                return;
            }

            AppSession.SignOut();
            new LoginWindow().Show();
            Close();
        }
    }
}
