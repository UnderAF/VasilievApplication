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
    public partial class EditAnimalDialog : Window
    {
        private readonly HttpClient _httpClient;
        private const string UPDATE_ANIMAL_URL = "https://cl621453.tw1.ru/Vasiliev/update_animal.php";
        private const string DELETE_ANIMAL_URL = "https://cl621453.tw1.ru/Vasiliev/delete_animal.php";

        private Animal _animal;

        public EditAnimalDialog(Animal animal)
        {
            InitializeComponent();
            _httpClient = new HttpClient();
            _animal = animal;
            LoadAnimalData();
        }

        private void LoadAnimalData()
        {
            NameBox.Text = _animal.name;
            AgeBox.Text = _animal.age.ToString();

            foreach (ComboBoxItem item in SpeciesBox.Items)
            {
                if (item.Content.ToString() == _animal.species)
                {
                    SpeciesBox.SelectedItem = item;
                    break;
                }
            }

            foreach (ComboBoxItem item in StatusBox.Items)
            {
                if (item.Content.ToString() == _animal.status)
                {
                    StatusBox.SelectedItem = item;
                    break;
                }
            }
        }

        private async void SaveButton_Click(object sender, RoutedEventArgs e)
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

            if (!int.TryParse(ageText, out int age) || age <= 0)
            {
                ShowStatus("Введите корректный возраст");
                return;
            }

            SaveButton.IsEnabled = false;
            SaveButton.Content = "Сохранение...";

            try
            {
                var data = new
                {
                    id = _animal.id,
                    name = name,
                    species = species,
                    age = age,
                    status = status
                };

                string json = JsonSerializer.Serialize(data);
                var content = new StringContent(json, Encoding.UTF8, "application/json");
                var response = await _httpClient.PostAsync(UPDATE_ANIMAL_URL, content);
                var responseBody = await response.Content.ReadAsStringAsync();
                var result = JsonSerializer.Deserialize<UpdateResponse>(responseBody);

                if (result != null && result.success)
                {
                    MessageBox.Show("Данные сохранены!", "Успех", MessageBoxButton.OK, MessageBoxImage.Information);
                    DialogResult = true;
                    Close();
                }
                else
                {
                    ShowStatus(result?.message ?? "Ошибка при сохранении");
                }
            }
            catch (Exception ex)
            {
                ShowStatus($"Ошибка: {ex.Message}");
            }
            finally
            {
                SaveButton.IsEnabled = true;
                SaveButton.Content = "Сохранить";
            }
        }

        private async void DeleteButton_Click(object sender, RoutedEventArgs e)
        {
            var result = MessageBox.Show($"Удалить животное '{_animal.name}'?", "Подтверждение",
                                       MessageBoxButton.YesNo, MessageBoxImage.Warning);

            if (result != MessageBoxResult.Yes) return;

            DeleteButton.IsEnabled = false;
            DeleteButton.Content = "Удаление...";

            try
            {
                var data = new { id = _animal.id };
                string json = JsonSerializer.Serialize(data);
                var content = new StringContent(json, Encoding.UTF8, "application/json");
                var response = await _httpClient.PostAsync(DELETE_ANIMAL_URL, content);
                var responseBody = await response.Content.ReadAsStringAsync();
                var deleteResult = JsonSerializer.Deserialize<UpdateResponse>(responseBody);

                if (deleteResult != null && deleteResult.success)
                {
                    MessageBox.Show("Животное удалено!", "Успех", MessageBoxButton.OK, MessageBoxImage.Information);
                    DialogResult = true;
                    Close();
                }
                else
                {
                    ShowStatus(deleteResult?.message ?? "Ошибка при удалении");
                }
            }
            catch (Exception ex)
            {
                ShowStatus($"Ошибка: {ex.Message}");
            }
            finally
            {
                DeleteButton.IsEnabled = true;
                DeleteButton.Content = "Удалить";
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