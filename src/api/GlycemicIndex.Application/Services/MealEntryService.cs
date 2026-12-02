using GlycemicIndex.Application.Dtos;
using GlycemicIndex.Application.Mappings;
using GlycemicIndex.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace GlycemicIndex.Application.Services;

public class MealEntryService(IDbContextGI dbContext) : IMealEntryService
{
    public async Task<MealEntryResponseDto> AddMealEntryAsync(MealEntryUpsertDto dto)
    {
        if ((dto.FoodProductId.HasValue && dto.DishId.HasValue) || (!dto.FoodProductId.HasValue && !dto.DishId.HasValue))
        {
            throw new Exception("There must be either food product or dish specified");
        }
        if (dto.FoodProductId.HasValue && dto.QuantityGrams <= 0)
        {
            throw new Exception("Quantity in grams must be greater than zero");
        }
        if (dto.DishId.HasValue && dto.Portions is <= 0)
        {
            throw new Exception("Portions must be greater than zero");
        }
        MealEntry mealEntry;
        var meal = await dbContext.Meals.FirstOrDefaultAsync(x => x.Date == dto.Date && x.MealCategoryId == dto.MealCategoryId);
        if (meal == null)
        {
            var mealCategory = await dbContext.MealCategories.FirstOrDefaultAsync(x => x.Id == dto.MealCategoryId);
            if (mealCategory == null)
            {
                throw new Exception($"Meal category with id {dto.MealCategoryId} not found");
            }
            meal = new Meal(dto.Date, mealCategory);
        }
        bool isFoodProduct = dto.FoodProductId.HasValue;
        if (isFoodProduct)
        {
            var foodProduct = await dbContext.FoodProducts.FirstOrDefaultAsync(x => x.Id == dto.FoodProductId);
            if (foodProduct == null)
            {
                throw new Exception($"Food product with id {dto.FoodProductId} not found");
            }
            mealEntry = new MealEntry(meal, foodProduct, dto.QuantityGrams);
            dbContext.MealEntries.Add(mealEntry);
            await dbContext.SaveChangesAsync();
        }
        else
        {
            var dish = await dbContext.Dishes.FirstOrDefaultAsync(x => x.Id == dto.DishId);
            if (dish == null)
            {
                throw new Exception($"Dish with id {dto.DishId} not found");
            }
            mealEntry = new MealEntry(meal, dish, dto.Portions ?? 1);
            dbContext.MealEntries.Add(mealEntry);
            await dbContext.SaveChangesAsync();
        }


        return mealEntry.ToDto();
    }

    public Task<bool> DeleteMealEntryAsync(int mealEntryId)
    {
        throw new NotImplementedException();
    }

    public Task<MealEntryResponseDto> UpdateMealEntryAsync(MealEntryUpsertDto mealEntry)
    {
        throw new NotImplementedException();
    }
}
