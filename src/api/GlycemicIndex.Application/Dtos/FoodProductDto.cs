namespace GlycemicIndex.Application.Dtos;

public record FoodProductDto(
    int Id,
    string Name,
    int GlycemicIndex,
    decimal CaloriesPer100g,
    decimal ProteinPer100g,
    decimal CarbsPer100g,
    decimal FatPer100g,
    decimal FiberPer100g);