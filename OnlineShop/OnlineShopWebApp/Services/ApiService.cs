using OnlineShopWebApp.Interface;
using OnlineShopWebApp.Models;
using System.Net.Http.Headers;

namespace OnlineShopWebApp.Services
{
    public class ApiService : IApiService
    {
        private readonly HttpClient _httpClient;
        private string? _cachedToken; // 2. КЭШ токена в памяти
        public ApiService(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }       
                        
        // Пример использования для GET запросов
        public async Task<T?> GetAsync<T>(string endpoint)
        {
           return await _httpClient.GetFromJsonAsync<T>(endpoint);
        }
        public async Task<HttpResponseMessage> PostAsync<T>(string endpoint, T content)
        {
            return await _httpClient.PostAsJsonAsync(endpoint, content);
        }
        public async Task<HttpResponseMessage> DeleteAsync(string endpoint)
        {
            return await _httpClient.DeleteAsync(endpoint);
        }
    }

}

