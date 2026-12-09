using System.ComponentModel.DataAnnotations;

namespace Casino.Web.Models;

// Tělo PUT /users/{id} (JSON z admin panelu). Password = null nebo "" → heslo se nemění.
public class UpdateUserRequest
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

    public bool IsBlocked { get; set; }

    public string? Password { get; set; }
}
