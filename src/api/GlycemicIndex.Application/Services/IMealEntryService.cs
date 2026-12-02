using GlycemicIndex.Application.Dtos;

namespace GlycemicIndex.Application.Services;

public interface IMealEntryService
{
    Task<MealEntryResponseDto> AddMealEntryAsync(MealEntryUpsertDto mealEntry);
    Task<bool> DeleteMealEntryAsync(int mealEntryId);
    Task<MealEntryResponseDto> UpdateMealEntryAsync(MealEntryUpsertDto mealEntry);
}