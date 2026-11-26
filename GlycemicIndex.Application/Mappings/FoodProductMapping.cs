using GlycemicIndex.Application.Dtos;
using GlycemicIndex.Domain.Entities;

namespace GlycemicIndex.Application.Mappings;

public static class FoodProductMapping
{
    public static FoodProductDto ToDto(this FoodProduct product)
    {
        return new(
            product.Id,
            product.Name,
            product.GlycemicIndex,
            product.CaloriesPer100g,
            product.ProteinPer100g,
            product.CarbsPer100g,
            product.FatPer100g,
            product.FiberPer100g);
    }
}