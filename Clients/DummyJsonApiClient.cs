using System.Net.Http.Headers;
using System.Net.Http.Json;
using DummyJson.ApiTests.Models;

namespace DummyJson.ApiTests.Clients;

public sealed class DummyJsonApiClient : IDisposable
{
    private readonly HttpClient _httpClient;

    public DummyJsonApiClient(string baseUrl = "https://dummyjson.com")
    {
        _httpClient = new HttpClient
        {
            BaseAddress = new Uri(baseUrl.TrimEnd('/') + "/"),
            Timeout = TimeSpan.FromSeconds(30)
        };
        _httpClient.DefaultRequestHeaders.Accept.Add(
            new MediaTypeWithQualityHeaderValue("application/json"));
    }

    public Task<HttpResponseMessage> LoginAsync(LoginRequest request) =>
        _httpClient.PostAsJsonAsync("auth/login", request);

    public async Task<HttpResponseMessage> GetCurrentUserAsync(string accessToken)
    {
        using var message = new HttpRequestMessage(HttpMethod.Get, "auth/me");
        message.Headers.Authorization = new AuthenticationHeaderValue("Bearer", accessToken);
        return await _httpClient.SendAsync(message);
    }

    public Task<HttpResponseMessage> FilterUsersByHairColorAsync(string color) =>
        _httpClient.GetAsync($"users/filter?key=hair.color&value={Uri.EscapeDataString(color)}");

    public Task<HttpResponseMessage> AddUserAsync(CreateUserRequest request) =>
        _httpClient.PostAsJsonAsync("users/add", request);

    public Task<HttpResponseMessage> SearchProductsAsync(string query) =>
        _httpClient.GetAsync($"products/search?q={Uri.EscapeDataString(query)}");

    public Task<HttpResponseMessage> GetPaginatedProductsAsync(int limit, int skip, string select) =>
        _httpClient.GetAsync($"products?limit={limit}&skip={skip}&select={Uri.EscapeDataString(select)}");

    public Task<HttpResponseMessage> UpdateProductAsync(int productId, UpdateProductTitleRequest request) =>
        _httpClient.PutAsJsonAsync($"products/{productId}", request);

    public Task<HttpResponseMessage> AddCartAsync(AddCartRequest request) =>
        _httpClient.PostAsJsonAsync("carts/add", request);

    public Task<HttpResponseMessage> DeleteCartAsync(int cartId) =>
        _httpClient.DeleteAsync($"carts/{cartId}");

    public void Dispose() => _httpClient.Dispose();
}
