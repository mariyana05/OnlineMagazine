namespace OnlineShopWebApp.Interface
{
    public interface IApiService
    {
        Task<T?> GetAsync<T>(string endpoint);      
        Task<HttpResponseMessage> PostAsync<T>(string endpoint, T content);
        Task<HttpResponseMessage> DeleteAsync(string endpoint);
    }
}
