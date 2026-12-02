using GlycemicIndex.Domain.Entities;

namespace GlycemicIndex.Application.Dtos;

public record MealEntryResponseDto(
    int Id,
    int MealId,
    Meal Meal,
    
    int? FoodProductId,
    FoodProduct? FoodProduct,
    
    decimal QuantityGrams,

    int? DishId,
    Dish? Dish,
    
    decimal? Portions,
    
    decimal Calories,
    decimal Protein,
    decimal Carbs,
    decimal Fat,
    decimal Fiber,

    int GlycemicIndex
);