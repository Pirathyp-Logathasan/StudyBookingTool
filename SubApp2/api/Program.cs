using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using StudyBookingTool.DAL;
using StudyBookingTool.DTOs;
using StudyBookingTool.Models;
using Scalar.AspNetCore;
using Serilog;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers(options =>
{
    // An empty token ("") should give 401 from the controller, not a 400 "field is required".
    options.SuppressImplicitRequiredAttributeForNonNullableReferenceTypes = true;
})
.AddJsonOptions(options =>
{
    options.JsonSerializerOptions.ReferenceHandler = // Prevents circular reference exceptions
    System.Text.Json.Serialization.ReferenceHandler.IgnoreCycles;
})
.ConfigureApiBehaviorOptions(options =>
{
    // Invalid JSON or wrong types answer with { reason } like every other error.
    options.InvalidModelStateResponseFactory = context =>
    {
        var field = context.ModelState
            .Where(entry => entry.Value?.Errors.Count > 0)
            .Select(entry => entry.Key.TrimStart('$', '.'))
            .FirstOrDefault();
        var reason = string.IsNullOrEmpty(field) ? "Invalid request." : $"Invalid value for '{field}'.";
        return new BadRequestObjectResult(new ApiError(reason));
    };
});

builder.Services.AddOpenApi(); // 2. Native .Net OpenAPI Support

builder.Services.AddDbContext<StudyDbContext>(options =>
{
    options.UseSqlite(builder.Configuration.GetConnectionString("DbContextConnection"));
});

builder.Services.AddCors(options => // CORS Policy for React Frontend Integration
{
    options.AddPolicy("CorsPolicy", policy =>
    policy.SetIsOriginAllowed(origin => new Uri(origin).Host == "localhost") // Allows any port on localhost
        .AllowAnyMethod().AllowAnyHeader().AllowCredentials());
});

builder.Services.AddScoped<IRoomRepository, RoomRepository>();
builder.Services.AddScoped<IReservationRepository, ReservationRepository>();
builder.Services.AddScoped<IAttributeRepository, AttributeRepository>();
builder.Services.AddScoped<IBuildingRepository, BuildingRepository>();
builder.Services.AddScoped<IUserRepository, UserRepository>();
builder.Services.AddSingleton<IPasswordHasher<User>, PasswordHasher<User>>();


var loggerConfiguration = new LoggerConfiguration()
    .MinimumLevel.Information()
    .WriteTo.File($"Logs/api_{DateTime.Now:yyyyMMdd_HHmmss}.log");

var logger = loggerConfiguration.CreateLogger();
builder.Logging.AddSerilog(logger);

var app = builder.Build();

DBInit.EnsureCreated(app);

if (app.Environment.IsDevelopment())
{
    DBInit.Seed(app);
    app.MapOpenApi(); // Serve modern OpenAPI document endpoint (/openapi/v1.json)
    app.MapScalarApiReference(); // Serve Scalar Interactive API Documentation UI (/scalar/v1)
}

app.UseCors("CorsPolicy");
app.MapStaticAssets();
app.MapControllers();

app.MapGet("/api/status", () => "Server is running");

// Unknown endpoints also answer with { reason }
app.MapFallback(() => Results.Json(new ApiError("Endpoint not found."), statusCode: StatusCodes.Status404NotFound));

app.Run();
