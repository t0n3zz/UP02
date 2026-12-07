using System;
using System.IO;
using System.Windows;
using System.Windows.Input;
using System.Windows.Media.Imaging;
using BikeStore.Data;
using BikeStore.Helpers;
using BikeStore.Models;

namespace BikeStore.Views
{
    public partial class LoginWindow : Window
    {
        public LoginWindow()
        {
            InitializeComponent();
            LoadLogo();
            LoginTextBox.Focus();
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

        private void SignInButton_Click(object sender, RoutedEventArgs e)
        {
            SignIn();
        }

        private void PasswordBoxField_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.Key == Key.Enter)
            {
                SignIn();
            }
        }

        private void SignIn()
        {
            string login = LoginTextBox.Text.Trim();
            string password = PasswordBoxField.Password;

            if (login.Length == 0)
            {
                Dialogs.ShowWarning("Не заполнено поле «Логин».\n\n" +
                                    "Введите логин учётной записи и повторите вход.");
                LoginTextBox.Focus();
                return;
            }

            if (password.Length == 0)
            {
                Dialogs.ShowWarning("Не заполнено поле «Пароль».\n\n" +
                                    "Введите пароль учётной записи и повторите вход.");
                PasswordBoxField.Focus();
                return;
            }

            User user;

            try
            {
                user = UserRepository.Authenticate(login, password);
            }
            catch (Exception exception)
            {
                Dialogs.ShowError("Не удалось обратиться к базе данных при проверке учётной записи.\n\n" +
                                  "Текст ошибки: " + exception.Message);
                return;
            }

            if (user == null)
            {
                Dialogs.ShowError("Неверный логин или пароль.\n\n" +
                                  "Проверьте раскладку клавиатуры и регистр символов, " +
                                  "затем повторите попытку входа.");
                PasswordBoxField.Clear();
                PasswordBoxField.Focus();
                return;
            }

            OpenMainWindow(user);
        }

        private void GuestButton_Click(object sender, RoutedEventArgs e)
        {
            AppSession.SignInAsGuest();
            OpenMainWindow(AppSession.CurrentUser);
        }

        private void OpenMainWindow(User user)
        {
            AppSession.CurrentUser = user;
            MainWindow main = new MainWindow();
            main.Show();
            Close();
        }
    }
}
