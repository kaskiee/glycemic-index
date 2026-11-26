using GlycemicIndex.Application.Dtos;
using GlycemicIndex.Application.Mappings;
using Microsoft.EntityFrameworkCore;

namespace GlycemicIndex.Application.Services;

public sealed class FoodProductsService(IDbContextGI context) : IFoodProductsService
{

    private const int MaxPageSize = 50;
        
    public async Task<PagedResult<FoodProductDto>> SearchAsync(
        string? search, int pageNumber, int pageSize, CancellationToken cancellationToken = default)
    {
        if (pageNumber < 1)
        {
            throw new ArgumentException("Page number must be at least 1");
        }
        
        if (pageSize is < 1 or > MaxPageSize)
        {
            throw new ArgumentException($"Page size must be between 1 and {MaxPageSize}");
        }

        var term = search?.Trim().ToLowerInvariant();
        var query = context.FoodProducts.AsNoTracking();

        if (!string.IsNullOrEmpty(term))
        {
            query = query.Where(x => x.Name.ToLower().Contains(term));
        }

        var totalCount = await query.CountAsync(cancellationToken);

        var items = await query
            .OrderBy(x => x.Name)
            .ThenBy(x => x.Id)
            .Skip((pageNumber - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync(cancellationToken);

        return new PagedResult<FoodProductDto>(
            items.Select(x => x.ToDto()).ToList(), pageNumber, pageSize, totalCount);
    }

    public async Task<FoodProductDto?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        var product = await context.FoodProducts
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.Id == id, cancellationToken);

        return product?.ToDto();
    }
}