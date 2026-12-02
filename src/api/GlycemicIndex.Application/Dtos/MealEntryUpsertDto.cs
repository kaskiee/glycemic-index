namespace GlycemicIndex.Application.Dtos;

public record MealEntryUpsertDto(
    int Id,
    int MealCategoryId,
    int? FoodProductId,
    int? DishId,
    DateOnly Date,
    decimal QuantityGrams,
    decimal? Portions
);