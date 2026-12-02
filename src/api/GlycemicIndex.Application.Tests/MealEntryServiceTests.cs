using FluentAssertions;
using GlycemicIndex.Application.Dtos;
using GlycemicIndex.Application.Services;
using GlycemicIndex.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using MockQueryable.NSubstitute;
using NSubstitute;
using Xunit;

namespace GlycemicIndex.Application.Tests;

public class MealEntryServiceTests
{
    private static readonly DateOnly TestDate = new(2026, 12, 1);
    private const int CategoryId = 3;

    private readonly List<MealCategory> _mealCategories = [];
    private readonly List<FoodProduct> _foodProducts = [];
    private readonly List<Dish> _dishes = [];
    private readonly List<Meal> _meals = [];
    private readonly DbSet<MealEntry> _mealEntriesDbSet;
    private readonly IDbContextGI _dbContext;
    private readonly MealEntryService _service;

    public MealEntryServiceTests()
    {
        var mealCategoriesDbSet = _mealCategories.BuildMockDbSet();
        var foodProductsDbSet = _foodProducts.BuildMockDbSet();
        var dishesDbSet = _dishes.BuildMockDbSet();
        var mealsDbSet = _meals.BuildMockDbSet();
        _mealEntriesDbSet = new List<MealEntry>().BuildMockDbSet();

        _dbContext = Substitute.For<IDbContextGI>();
        _dbContext.MealCategories.Returns(mealCategoriesDbSet);
        _dbContext.FoodProducts.Returns(foodProductsDbSet);
        _dbContext.Dishes.Returns(dishesDbSet);
        _dbContext.Meals.Returns(mealsDbSet);
        _dbContext.MealEntries.Returns(_mealEntriesDbSet);
        _dbContext.SaveChangesAsync(Arg.Any<CancellationToken>()).Returns(1);
        _service = new MealEntryService(_dbContext);
    }

    private static MealCategory Category(int id = CategoryId) => new() { Id = id, Name = "Breakfast", IsEnabled = true };

    private static FoodProduct AppleProduct() => new()
    {
        Id = 1,
        Name = "Apple",
        GlycemicIndex = 35,
        CaloriesPer100g = 52m,
        ProteinPer100g = 0.3m,
        CarbsPer100g = 13.8m,
        FatPer100g = 0.2m,
        FiberPer100g = 2.4m
    };

    private static Dish FruitSaladDish() => new()
    {
        Id = 2,
        Name = "Fruit salad",
        PortionCount = 4m
    };

    private static MealEntryUpsertDto ForFoodProduct(int productId, decimal grams, int categoryId = CategoryId, DateOnly? date = null)
        => new(Id: 0, MealCategoryId: categoryId, FoodProductId: productId, DishId: null,
            Date: date ?? TestDate, QuantityGrams: grams, Portions: null);

    private static MealEntryUpsertDto ForDish(int dishId, decimal? portions, int categoryId = CategoryId, DateOnly? date = null)
        => new(Id: 0, MealCategoryId: categoryId, FoodProductId: null, DishId: dishId,
            Date: date ?? TestDate, QuantityGrams: 0m, Portions: portions);

    private static MealEntryResponseDto ExpectedResponse(
        Meal meal,
        decimal quantityGrams,
        decimal? portions = null,
        FoodProduct? foodProduct = null,
        Dish? dish = null)
        => new(
            Id: 0,
            MealId: 0,
            Meal: meal,
            FoodProductId: null,
            FoodProduct: foodProduct,
            QuantityGrams: quantityGrams,
            DishId: null,
            Dish: dish,
            Portions: portions,
            Calories: 0m,
            Protein: 0m,
            Carbs: 0m,
            Fat: 0m,
            Fiber: 0m,
            GlycemicIndex: 0);

    [Fact]
    public async Task AddMealEntryAsync_WhenBothFoodProductAndDishSet_Throws()
    {
        var dto = new MealEntryUpsertDto(Id: 0, MealCategoryId: CategoryId, FoodProductId: 1, DishId: 2,
            Date: TestDate, QuantityGrams: 150m, Portions: 1m);

        var act = () => _service.AddMealEntryAsync(dto);

        (await act.Should().ThrowAsync<Exception>())
            .WithMessage("There must be either food product or dish specified");
        _mealEntriesDbSet.DidNotReceive().Add(Arg.Any<MealEntry>());
    }

    [Fact]
    public async Task AddMealEntryAsync_WhenNeitherFoodProductNorDishSet_Throws()
    {
        var dto = new MealEntryUpsertDto(Id: 0, MealCategoryId: CategoryId, FoodProductId: null, DishId: null,
            Date: TestDate, QuantityGrams: 150m, Portions: null);

        var act = () => _service.AddMealEntryAsync(dto);

        (await act.Should().ThrowAsync<Exception>())
            .WithMessage("There must be either food product or dish specified");
        _mealEntriesDbSet.DidNotReceive().Add(Arg.Any<MealEntry>());
        await _dbContext.DidNotReceive().SaveChangesAsync(Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task AddMealEntryAsync_WhenCategoryDoesNotExist_Throws()
    {
        _mealCategories.Add(Category());
        var dto = ForFoodProduct(productId: 1, grams: 150m, categoryId: 42);

        var act = () => _service.AddMealEntryAsync(dto);

        (await act.Should().ThrowAsync<Exception>())
            .WithMessage("Meal category with id 42 not found");
        _mealEntriesDbSet.DidNotReceive().Add(Arg.Any<MealEntry>());
        await _dbContext.DidNotReceive().SaveChangesAsync(Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task AddMealEntryAsync_WhenMealExistsForDateAndCategory_UsesExistingMeal()
    {
        var category = Category();
        var existingMeal = new Meal(TestDate, category) { Id = 7, MealCategoryId = CategoryId };
        _mealCategories.Add(category);
        _meals.Add(existingMeal);
        _foodProducts.Add(AppleProduct());

        var result = await _service.AddMealEntryAsync(ForFoodProduct(productId: 1, grams: 150m));

        result.Meal.Should().BeSameAs(existingMeal);
        result.Should().BeEquivalentTo(ExpectedResponse(existingMeal, quantityGrams: 150m, foodProduct: AppleProduct()));
        _mealEntriesDbSet.Received(1).Add(Arg.Any<MealEntry>());
        await _dbContext.Received(1).SaveChangesAsync(Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task AddMealEntryAsync_WhenMealExistsForOtherDate_CreatesNewMeal()
    {
        var category = Category();
        var existingMeal = new Meal(TestDate, category) { Id = 7, MealCategoryId = CategoryId };
        _mealCategories.Add(category);
        _meals.Add(existingMeal);
        _foodProducts.Add(AppleProduct());

        var result = await _service.AddMealEntryAsync(ForFoodProduct(productId: 1, grams: 150m, date: new DateOnly(2026, 11, 30)));

        result.Should().BeEquivalentTo(ExpectedResponse(
            new Meal(new DateOnly(2026, 11, 30), category), quantityGrams: 150m, foodProduct: AppleProduct()));
        _mealEntriesDbSet.Received(1).Add(Arg.Any<MealEntry>());
        await _dbContext.Received(1).SaveChangesAsync(Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task AddMealEntryAsync_WhenNoMealExistsYet_CreatesNewMealForDateAndCategory()
    {
        var category = Category();
        _mealCategories.Add(category);
        _foodProducts.Add(AppleProduct());

        var result = await _service.AddMealEntryAsync(ForFoodProduct(productId: 1, grams: 150m));

        result.Should().BeEquivalentTo(ExpectedResponse(
            new Meal(TestDate, category), quantityGrams: 150m, foodProduct: AppleProduct()));
        _mealEntriesDbSet.Received(1).Add(Arg.Any<MealEntry>());
        await _dbContext.Received(1).SaveChangesAsync(Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task AddMealEntryAsync_WithFoodProduct_SavesEntry()
    {
        _mealCategories.Add(Category());
        var apple = AppleProduct();
        _foodProducts.Add(apple);

        var result = await _service.AddMealEntryAsync(ForFoodProduct(productId: 1, grams: 150m));

        result.Should().BeEquivalentTo(ExpectedResponse(
            new Meal(TestDate, Category()), quantityGrams: 150m, foodProduct: apple));
        _mealEntriesDbSet.Received(1).Add(Arg.Any<MealEntry>());
        await _dbContext.Received(1).SaveChangesAsync(Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task AddMealEntryAsync_WithUnknownFoodProduct_Throws()
    {
        _mealCategories.Add(Category());
        var dto = ForFoodProduct(productId: 99, grams: 150m);

        var act = () => _service.AddMealEntryAsync(dto);

        (await act.Should().ThrowAsync<Exception>())
            .WithMessage("Food product with id 99 not found");
        _mealEntriesDbSet.DidNotReceive().Add(Arg.Any<MealEntry>());
        await _dbContext.DidNotReceive().SaveChangesAsync(Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task AddMealEntryAsync_WithDish_SavesEntryWithPortions()
    {
        _mealCategories.Add(Category());
        var dish = FruitSaladDish();
        _dishes.Add(dish);

        var result = await _service.AddMealEntryAsync(ForDish(dishId: 2, portions: 2m));

        result.Should().BeEquivalentTo(ExpectedResponse(
            new Meal(TestDate, Category()), quantityGrams: 0m, portions: 2m, dish: dish));
        _mealEntriesDbSet.Received(1).Add(Arg.Any<MealEntry>());
        await _dbContext.Received(1).SaveChangesAsync(Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task AddMealEntryAsync_WithDishAndNoPortionsSpecified_DefaultsToOnePortion()
    {
        _mealCategories.Add(Category());
        var dish = FruitSaladDish();
        _dishes.Add(dish);

        var result = await _service.AddMealEntryAsync(ForDish(dishId: 2, portions: null));

        result.Should().BeEquivalentTo(ExpectedResponse(
            new Meal(TestDate, Category()), quantityGrams: 0m, portions: 1m, dish: dish));
        _mealEntriesDbSet.Received(1).Add(Arg.Any<MealEntry>());
        await _dbContext.Received(1).SaveChangesAsync(Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task AddMealEntryAsync_WithUnknownDish_Throws()
    {
        _mealCategories.Add(Category());
        var dto = ForDish(dishId: 99, portions: 1m);

        var act = () => _service.AddMealEntryAsync(dto);

        (await act.Should().ThrowAsync<Exception>())
            .WithMessage("Dish with id 99 not found");
        _mealEntriesDbSet.DidNotReceive().Add(Arg.Any<MealEntry>());
        await _dbContext.DidNotReceive().SaveChangesAsync(Arg.Any<CancellationToken>());
    }
}