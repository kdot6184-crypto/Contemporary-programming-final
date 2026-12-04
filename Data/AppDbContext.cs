using Microsoft.EntityFrameworkCore;
using StudentFavoritesApi.Models;

namespace StudentFavoritesApi.Data;

public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
    public DbSet<StudentProfile> StudentProfiles => Set<StudentProfile>();
    public DbSet<FavoriteChoice> FavoriteChoices => Set<FavoriteChoice>();
}
