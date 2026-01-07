using System.Net.Http.Json;
using WEB_253551_URBANOVICH.Domain.Entities;
using WEB_253551_URBANOVICH.Domain.Models;

namespace WEB_253551_URBANOVICH.Blazor.Services;

public sealed class DataService : IDataService
{
    private readonly IHttpClientFactory _httpClientFactory;
    private readonly IConfiguration _configuration;

    private readonly List<Category> _categories = new();
    private readonly List<Dish> _dishes = new();

    public event Action? DataChanged;

    public IReadOnlyList<Category> Categories => _categories;
    public IReadOnlyList<Dish> Dishes => _dishes;

    public string? SelectedCategory { get; private set; }
    public int CurrentPage { get; private set; } = 1;
    public int TotalPages { get; private set; } = 1;
    public int PageSize { get; private set; }

    private string ApiBaseUrl => _configuration["Api:BaseUrl"]?.TrimEnd('/')
        ?? "https://localhost:7002";

    public DataService(IHttpClientFactory httpClientFactory, IConfiguration configuration)
    {
        _httpClientFactory = httpClientFactory;
        _configuration = configuration;
        PageSize = int.TryParse(_configuration["Api:PageSize"], out var ps) && ps > 0 ? ps : 3;
    }

    public async Task InitializeAsync(CancellationToken ct = default)
    {
        await GetCategoryListAsync(ct);
        await RefreshDishesAsync(ct);
    }

    public async Task SetCategoryAsync(string? categoryNormalizedName, CancellationToken ct = default)
    {
        SelectedCategory = string.IsNullOrWhiteSpace(categoryNormalizedName) ? null : categoryNormalizedName;
        CurrentPage = 1;
        await RefreshDishesAsync(ct);
    }

    public async Task SetPageAsync(int pageNo, CancellationToken ct = default)
    {
        if (pageNo < 1) pageNo = 1;
        if (pageNo > TotalPages) pageNo = TotalPages;

        CurrentPage = pageNo;
        await RefreshDishesAsync(ct);
    }

    public async Task RefreshDishesAsync(CancellationToken ct = default)
    {
        var client = _httpClientFactory.CreateClient();

        var uri = $"{ApiBaseUrl}/api/dishes?" +
                  $"category={Uri.EscapeDataString(SelectedCategory ?? string.Empty)}&" +
                  $"pageNo={CurrentPage}&pageSize={PageSize}";

        var response = await client.GetFromJsonAsync<ResponseData<ListModel<Dish>>>(uri, ct);
        _dishes.Clear();

        if (response?.IsSuccess == true && response.Data != null)
        {
            _dishes.AddRange(response.Data.Items);
            CurrentPage = response.Data.CurrentPage;
            TotalPages = response.Data.TotalPages;
        }
        else
        {
            TotalPages = 1;
        }

        DataChanged?.Invoke();
    }

    public async Task<Dish?> GetDishByIdAsync(int id, CancellationToken ct = default)
    {
        var client = _httpClientFactory.CreateClient();
        var uri = $"{ApiBaseUrl}/api/dishes/byid/{id}";
        var response = await client.GetFromJsonAsync<ResponseData<Dish>>(uri, ct);
        return response?.IsSuccess == true ? response.Data : null;
    }

    private async Task GetCategoryListAsync(CancellationToken ct)
    {
        var client = _httpClientFactory.CreateClient();
        var uri = $"{ApiBaseUrl}/api/categories";
        var response = await client.GetFromJsonAsync<ResponseData<List<Category>>>(uri, ct);

        _categories.Clear();
        if (response?.IsSuccess == true && response.Data != null)
        {
            _categories.AddRange(response.Data);
        }

        DataChanged?.Invoke();
    }
}
