using MinimalAPI.Services;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

// registracia sluzby ThermometerService pre Dependency Injection
//builder.Services.AddScoped<IThermometerService, ThermometerService>();
builder.Services.AddSingleton<IThermometerService, ThermometerService>();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();

    // Pridanie podpory pre Swagger UI
    app.UseSwaggerUI(options =>
    {
        options.SwaggerEndpoint("/openapi/v1.json", "My Minimal API V1");
        options.RoutePrefix = "swagger"; // Or set to "" to serve at the root
    });
}

app.UseHttpsRedirection();

app.MapGet("/lastTemperature", (IThermometerService thermometerService) =>
{
    var lastTemp = thermometerService.GetLastTemperature();

    if (lastTemp is null)
        return Results.NotFound("No temperature readings available.");

    return Results.Ok(lastTemp);
})
.WithName("GetLastTemperature")
.Produces<double>(StatusCodes.Status200OK)
.Produces(StatusCodes.Status404NotFound);

app.MapPost("/addTemperature", (double temperature, IThermometerService thermometerService) =>
{
    thermometerService.AddTemperature(temperature);

    //return Results.Ok();
    return Results.Ok($"Teplota {temperature:F2} ulozena");
})
.WithName("AddTemperature")
.Produces(StatusCodes.Status200OK);

app.Run();

internal record WeatherForecast(DateOnly Date, int TemperatureC, string? Summary)
{
    public int TemperatureF => 32 + (int)(TemperatureC / 0.5556);
}
