using System.ComponentModel.DataAnnotations;

namespace StudentFavoritesApi.Models;

public class FavoriteChoice
{
    [Key] public int Id { get; set; }
    [Required, MaxLength(100)] public string FavoriteHobby { get; set; } = "";
    [Required, MaxLength(100)] public string FavoriteBreakfast { get; set; } = "";
    [Required, MaxLength(100)] public string FavoriteTeam { get; set; } = "";
    [Required, MaxLength(100)] public string FavoriteMusicGenre { get; set; } = "";
    [Required, MaxLength(100)] public string FavoriteMovie { get; set; } = "";
}
