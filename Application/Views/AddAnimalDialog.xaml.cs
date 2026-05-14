using System;
using System.Net.Http;
using System.Text;
using System.Text.Json;
using System.Windows;
using System.Windows.Controls;
using Application.Models;
using Application.Services;
using Application.Helpers;

namespace Application
{
    public partial class AddAnimalDialog : Window
    {
        private readonly HttpClient _httpClient;
        private const string ADD_ANIMAL_API_URL = "https://cl621453.tw1.ru/Vasiliev/add_animal.php";

        public AddAnimalDialog()
        {
            InitializeComponent();
            _httpClient = new HttpClient();
        }

        private async void AddButton_Click(object sender, RoutedEventArgs e)
        {
            string name = NameBox.Text.Trim();
            string species = (SpeciesBox.SelectedItem as ComboBoxItem)?.Content.ToString() ?? "";
            string ageText = AgeBox.Text.Trim();
            string status = (StatusBox.SelectedItem as ComboBoxItem)?.Content.ToString() ?? "";

            if (string.IsNullOrEmpty(name))
            {
                ShowStatus("Введите кличку");
                return;
            }

            if (string.IsNullOrEmpty(species))
            {
                ShowStatus("Выберите вид");
                return;
            }

            if (!int.TryParse(ageText, out int age) || age <= 0)
            {
                ShowStatus("Введите корректный возраст");
                return;
            }

            if (string.IsNullOrEmpty(status))
            {
                ShowStatus("Выберите статус");
                return;
            }

            AddButton.IsEnabled = false;
            AddButton.Content = "Добавление...";

            try
            {
                var animalData = new
                {
                    name = name,
                    species = species,
                    age = age,
                    status = status
                };

                string json = JsonSerializer.Serialize(animalData);

                var content = new StringContent(json, Encoding.UTF8, "application/json");
                HttpResponseMessage response = await _httpClient.PostAsync(ADD_ANIMAL_API_URL, content);
                string responseBody = await response.Content.ReadAsStringAsync();

                var result = JsonSerializer.Deserialize<AddAnimalResponse>(responseBody);

                if (result != null && result.success)
                {
                    DialogResult = true;
                    Close();
                }
                else
                {
                    ShowStatus(result?.message ?? "Ошибка при добавлении");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка: {ex.Message}");
                ShowStatus($"Ошибка: {ex.Message}");
            }
            finally
            {
                AddButton.IsEnabled = true;
                AddButton.Content = "Добавить";
            }
        }

        private void CancelButton_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
            Close();
        }

        private void ShowStatus(string message)
        {
            StatusText.Text = message;
            var timer = new System.Windows.Threading.DispatcherTimer();
            timer.Interval = TimeSpan.FromSeconds(3);
            timer.Tick += (s, ev) => { StatusText.Text = ""; timer.Stop(); };
            timer.Start();
        }
    }
}