using Microsoft.EntityFrameworkCore;
using StudentFavoritesApi.Data;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlite(builder.Configuration.GetConnectionString("DefaultConnection")
        ?? "Data Source=studentfavorites.db"));
builder.Services.AddOpenApiDocument(settings =>
{
    settings.Title = "Student Favorites API";
    settings.Version = "v1";
});

var app = builder.Build();

// Code First: creates the database and tables from the entity classes.
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    db.Database.EnsureCreated();
}

app.UseOpenApi();
app.UseSwaggerUi();
app.MapControllers();
app.Run();
