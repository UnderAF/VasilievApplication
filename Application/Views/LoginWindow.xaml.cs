using System;
using System.Net.Http;
using System.Text;
using System.Text.Json;
using System.Windows;
using System.Windows.Input;
using Application.Models;
using Application.Services;
using Application.Helpers;

namespace Application
{
    public partial class LoginWindow : Window
    {
        private readonly HttpClient _httpClient;
        private const string LOGIN_API_URL = "https://cl621453.tw1.ru/Vasiliev/login.php";

        public LoginWindow()
        {
            InitializeComponent();
            _httpClient = new HttpClient();
        }

        private void Window_Loaded(object sender, RoutedEventArgs e)
        {
            LoginBox.Focus();
        }

        private async void LoginButton_MouseDown(object sender, MouseButtonEventArgs e)
        {
            string login = LoginBox.Text.Trim();
            string password = PasswordBox.Password;

            var client = new HttpClient();
            var data = new { username = login, password = password };
            string json = JsonSerializer.Serialize(data);
            var content = new StringContent(json, Encoding.UTF8, "application/json");

            var response = await client.PostAsync("https://cl621453.tw1.ru/Vasiliev/login.php", content);
            string responseBody = await response.Content.ReadAsStringAsync();
            var result = JsonSerializer.Deserialize<LoginResponse>(responseBody);

            if (result.success)
            {
                App.Current.Properties["UserId"] = result.user.id;
                App.Current.Properties["UserRole"] = result.user.role;
                App.Current.Properties["UserName"] = result.user.name;

                MainWindow w = new MainWindow();
                w.Show();
                this.Close();
            }
            else
            {
                MessageBox.Show("Неверный логин или пароль");
            }
        }

        private void RegisterButton_MouseDown(object sender, MouseButtonEventArgs e)
        {
            var registerWindow = new RegisterWindow();
            registerWindow.Owner = this;
            if (registerWindow.ShowDialog() == true)
            {
                LoginBox.Clear();
                PasswordBox.Clear();
                LoginBox.Focus();
            }
        }
    }

    public class UserInfo
    {
        public int id { get; set; }
        public string name { get; set; } = "";
        public string role { get; set; } = "";
        public string username { get; set; } = "";
    }
}