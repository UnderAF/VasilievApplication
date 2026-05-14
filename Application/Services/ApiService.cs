using System;
using System.Net.Http;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using Application.Models;

namespace Application.Services
{
    public class ApiService
    {
        private readonly HttpClient _httpClient;
        private const string BASE_URL = "https://cl621453.tw1.ru/Vasiliev/";

        public ApiService()
        {
            _httpClient = new HttpClient();
        }

        public async Task<AnimalsResponse> GetAnimalsAsync()
        {
            var response = await _httpClient.GetAsync($"{BASE_URL}animals.php");
            var content = await response.Content.ReadAsStringAsync();
            return JsonSerializer.Deserialize<AnimalsResponse>(content);
        }

        public async Task<bool> AddAnimalAsync(Animal animal)
        {
            var json = JsonSerializer.Serialize(animal);
            var content = new StringContent(json, Encoding.UTF8, "application/json");
            var response = await _httpClient.PostAsync($"{BASE_URL}add_animal.php", content);
            var result = JsonSerializer.Deserialize<AddAnimalResponse>(await response.Content.ReadAsStringAsync());
            return result?.success ?? false;
        }

        public async Task<bool> UpdateAnimalAsync(Animal animal)
        {
            var json = JsonSerializer.Serialize(animal);
            var content = new StringContent(json, Encoding.UTF8, "application/json");
            var response = await _httpClient.PostAsync($"{BASE_URL}update_animal.php", content);
            var result = JsonSerializer.Deserialize<UpdateResponse>(await response.Content.ReadAsStringAsync());
            return result?.success ?? false;
        }

        public async Task<bool> DeleteAnimalAsync(int id)
        {
            var data = new { id = id };
            var json = JsonSerializer.Serialize(data);
            var content = new StringContent(json, Encoding.UTF8, "application/json");
            var response = await _httpClient.PostAsync($"{BASE_URL}delete_animal.php", content);
            var result = JsonSerializer.Deserialize<DeleteResponse>(await response.Content.ReadAsStringAsync());
            return result?.success ?? false;
        }
    }
}