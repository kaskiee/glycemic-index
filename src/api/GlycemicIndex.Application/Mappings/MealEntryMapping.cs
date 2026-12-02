using GlycemicIndex.Application.Dtos;
using GlycemicIndex.Domain.Entities;

namespace GlycemicIndex.Application.Mappings;

public static class MealEntryMapping
{
    public static MealEntryResponseDto ToDto(this MealEntry mealEntry)
    {
        return new(
            mealEntry.Id,
            mealEntry.MealId,
            mealEntry.Meal,

            mealEntry.FoodProductId,
            mealEntry.FoodProduct,

            mealEntry.QuantityGrams,

            mealEntry.DishId,
            mealEntry.Dish,

            mealEntry.Portions,

            mealEntry.Calories,
            mealEntry.Protein,
            mealEntry.Carbs,
            mealEntry.Fat,
            mealEntry.Fiber,

            mealEntry.GlycemicIndex);
    }
}
