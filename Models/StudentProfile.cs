using System.ComponentModel.DataAnnotations;

namespace StudentFavoritesApi.Models;

public class StudentProfile
{
    [Key] public int Id { get; set; }
    [Required, MaxLength(100)] public string FullName { get; set; } = "";
    [Required, MaxLength(150)] public string CollegeProgram { get; set; } = "";
    [Required, MaxLength(30)] public string YearInProgram { get; set; } = "";
    [Required, MaxLength(150)] public string FavoriteMajorCourse { get; set; } = "";
    [Required, MaxLength(150)] public string FavoriteElectiveCourse { get; set; } = "";
}
