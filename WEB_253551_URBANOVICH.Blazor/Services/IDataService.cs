using WEB_253551_URBANOVICH.Domain.Entities;

namespace WEB_253551_URBANOVICH.Blazor.Services;

public interface IDataService
{
    event Action? DataChanged;

    IReadOnlyList<Category> Categories { get; }
    IReadOnlyList<Dish> Dishes { get; }

    string? SelectedCategory { get; }
    int CurrentPage { get; }
    int TotalPages { get; }
    int PageSize { get; }

    Task InitializeAsync(CancellationToken ct = default);
    Task SetCategoryAsync(string? categoryNormalizedName, CancellationToken ct = default);
    Task SetPageAsync(int pageNo, CancellationToken ct = default);
    Task RefreshDishesAsync(CancellationToken ct = default);
    Task<Dish?> GetDishByIdAsync(int id, CancellationToken ct = default);
}
