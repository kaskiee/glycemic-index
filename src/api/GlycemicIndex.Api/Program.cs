using GlycemicIndex.Api.Endpoints;
using GlycemicIndex.Api.Middleware;
using GlycemicIndex.Application;
using GlycemicIndex.Infrastructure;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddInfrastructure(builder.Configuration);
builder.Services.AddApplication();

var app = builder.Build();

// Configure the HTTP request pipeline.
app.UseMiddleware<ExceptionHandlingMiddleware>();
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.MapHealthCheckEndpoints();
app.MapMealCategoriesEndpoints();
app.MapFoodProductsEndpoints();

app.Run();