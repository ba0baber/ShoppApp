using System.Net.Http.Json;
using BlazorClient.Models;

namespace BlazorClient.Services;

public class ProductService
{
    private readonly HttpClient _http;
    private const string Base = "api/products";

    public ProductService(HttpClient http) => _http = http;

    public async Task<List<Product>> GetAllAsync(
        string? category = null,
        string? search = null,
        bool? onlyActive = null,
        string sort = "id",
        string order = "asc")
    {
        var query = $"{Base}?sort={sort}&order={order}";
        if (!string.IsNullOrWhiteSpace(category)) query += $"&category={Uri.EscapeDataString(category)}";
        if (!string.IsNullOrWhiteSpace(search)) query += $"&search={Uri.EscapeDataString(search)}";
        if (onlyActive.HasValue) query += $"&onlyActive={onlyActive.Value}";

        return await _http.GetFromJsonAsync<List<Product>>(query) ?? new();
    }

    // Умный поиск с ранжированием
    public async Task<List<Product>> SmartSearchAsync(string query)
    {
        if (string.IsNullOrWhiteSpace(query))
            return new List<Product>();
            
        return await _http.GetFromJsonAsync<List<Product>>($"{Base}/smart-search?q={Uri.EscapeDataString(query)}") 
               ?? new List<Product>();
    }

    public async Task<Product?> GetByIdAsync(int id) =>
        await _http.GetFromJsonAsync<Product>($"{Base}/{id}");

    public async Task<(bool ok, string message, Product? product)> CreateAsync(Product product)
    {
        var response = await _http.PostAsJsonAsync(Base, product);
        if (response.IsSuccessStatusCode)
        {
            var created = await response.Content.ReadFromJsonAsync<Product>();
            return (true, "Товар добавлен", created);
        }
        var err = await TryReadError(response);
        return (false, err, null);
    }

    public async Task<(bool ok, string message)> UpdateAsync(int id, Product product)
    {
        var response = await _http.PutAsJsonAsync($"{Base}/{id}", product);
        if (response.IsSuccessStatusCode)
            return (true, "Товар обновлён");
        var err = await TryReadError(response);
        return (false, err);
    }

    public async Task<(bool ok, string message)> DeleteAsync(int id)
    {
        var response = await _http.DeleteAsync($"{Base}/{id}");
        if (response.IsSuccessStatusCode)
            return (true, "Товар удалён");
        var err = await TryReadError(response);
        return (false, err);
    }

    public async Task<List<string>> GetCategoriesAsync() =>
        await _http.GetFromJsonAsync<List<string>>($"{Base}/categories") ?? new();

    public async Task<Stats?> GetStatsAsync() =>
        await _http.GetFromJsonAsync<Stats>($"{Base}/stats");

    private static async Task<string> TryReadError(HttpResponseMessage r)
    {
        try
        {
            var obj = await r.Content.ReadFromJsonAsync<ErrorResponse>();
            return obj?.Message ?? r.ReasonPhrase ?? "Ошибка";
        }
        catch { return r.ReasonPhrase ?? "Ошибка"; }
    }
}

public record Stats(int Total, int Active, int Inactive, decimal TotalValue, double AvgPrice, int Categories);
public record ErrorResponse(string? Message);