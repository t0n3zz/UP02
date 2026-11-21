using System;
using System.IO;
using System.Windows;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using ToyStore.Helpers;
using ToyStore.Models;

namespace ToyStore.Views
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

        /// <summary>Shows the user's name and opens only what their role is allowed to see.</summary>
        private void ApplyRole()
        {
            User user = AppSession.CurrentUser;

            UserNameTextBlock.Text = user.FullName;
            UserRoleTextBlock.Text = user.RoleTitle;
            OrdersButton.Visibility = user.CanSeeOrders ? Visibility.Visible : Visibility.Collapsed;
            SignOutButton.Content = user.RoleTitle == Role.Guest ? "Ко входу" : "Выход";
        }

        /// <summary>Keeps the window title and the Back button in step with the open page.</summary>
        private void MainFrame_Navigated(object sender, NavigationEventArgs e)
        {
            BackButton.IsEnabled = MainFrame.CanGoBack;

            System.Windows.Controls.Page page = e.Content as System.Windows.Controls.Page;
            string pageTitle = page == null ? string.Empty : page.Title;

            Title = string.IsNullOrEmpty(pageTitle)
                ? "МирИгрушек"
                : "МирИгрушек — " + pageTitle;

            StatusTextBlock.Text = "Вы вошли как: " + AppSession.CurrentUser.RoleTitle;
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
