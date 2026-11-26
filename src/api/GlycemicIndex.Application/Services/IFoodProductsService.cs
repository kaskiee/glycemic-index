using GlycemicIndex.Application.Dtos;

namespace GlycemicIndex.Application.Services;

public interface IFoodProductsService
{
    Task<PagedResult<FoodProductDto>> SearchAsync(
        string? search, int pageNumber, int pageSize, CancellationToken cancellationToken = default);

    Task<FoodProductDto?> GetByIdAsync(int id, CancellationToken cancellationToken = default);
}