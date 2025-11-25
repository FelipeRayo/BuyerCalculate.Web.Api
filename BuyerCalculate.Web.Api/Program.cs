using BuyerCalculate.Api.Application.Interfaces;
using BuyerCalculate.Api.Application.Services;
using BuyerCalculate.Api.Web.Middlewares;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllers();
builder.Services.AddScoped<IFeeCalculator, FeeCalculator>();

// Nuevo sistema OpenAPI en .NET 10
builder.Services.AddOpenApi();

var app = builder.Build();

app.UseMiddleware<HandlerExceptionsMiddleware>();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();      // Expone: /openapi/v1.json
    app.MapSwagger();    // Expone Swagger UI en: /swagger
}

app.MapControllers();

app.Run();
