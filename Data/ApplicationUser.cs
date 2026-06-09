using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Identity;

namespace AttendanceApp.Data;

public class ApplicationUser : IdentityUser
{
    [Required, StringLength(100, MinimumLength = 2), Display(Name = "Фамилия")]
    public string LastName { get; set; } = string.Empty;

    [Required, StringLength(100, MinimumLength = 2), Display(Name = "Имя")]
    public string FirstName { get; set; } = string.Empty;

    [StringLength(100), Display(Name = "Отчество")]
    public string? Patronymic { get; set; }
}
