using System.ComponentModel.DataAnnotations;
using Casino.Domain.Enums;

namespace Casino.Web.Models;

// Tělo POST /users (JSON z admin panelu).
public class CreateUserRequest
{
    [Required(ErrorMessage = "Zadejte jméno.")]
    [StringLength(100, ErrorMessage = "Jméno může mít nejvýše 100 znaků.")]
    public string FirstName { get; set; } = string.Empty;

    [Required(ErrorMessage = "Zadejte příjmení.")]
    [StringLength(100, ErrorMessage = "Příjmení může mít nejvýše 100 znaků.")]
    public string LastName { get; set; } = string.Empty;

    [Required(ErrorMessage = "Zadejte e-mail.")]
    [EmailAddress(ErrorMessage = "Neplatný formát e-mailu.")]
    [StringLength(256, ErrorMessage = "E-mail může mít nejvýše 256 znaků.")]
    public string Email { get; set; } = string.Empty;

    [Required(ErrorMessage = "Zadejte heslo.")]
    public string Password { get; set; } = string.Empty;

    [Required(ErrorMessage = "Zadejte datum narození.")]
    public DateTime? DateOfBirth { get; set; }

    [Required(ErrorMessage = "Vyberte roli.")]
    public UserRole? Role { get; set; }
}
