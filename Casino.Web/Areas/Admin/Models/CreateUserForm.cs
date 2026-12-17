using System.ComponentModel.DataAnnotations;
using Casino.Application.Common;
using Casino.Domain.Enums;
using Casino.Web.Validation;

namespace Casino.Web.Areas.Admin.Models;

// Formulář „Nový uživatel“ v admin panelu (POST /admin/users/create, pole s prefixem CreateForm.).
public class CreateUserForm
{
    [Required(ErrorMessage = "Vyberte roli.")]
    [Display(Name = "Typ účtu")]
    public UserRole? Role { get; set; }

    [Required(ErrorMessage = "Zadejte jméno.")]
    [StringLength(100, ErrorMessage = "Jméno může mít nejvýše 100 znaků.")]
    [Display(Name = "Jméno")]
    public string FirstName { get; set; } = string.Empty;

    [Required(ErrorMessage = "Zadejte příjmení.")]
    [StringLength(100, ErrorMessage = "Příjmení může mít nejvýše 100 znaků.")]
    [Display(Name = "Příjmení")]
    public string LastName { get; set; } = string.Empty;

    [Required(ErrorMessage = "Zadejte e-mail.")]
    [EmailAddress(ErrorMessage = "Neplatný formát e-mailu.")]
    [StringLength(256, ErrorMessage = "E-mail může mít nejvýše 256 znaků.")]
    [Display(Name = "E-mail")]
    public string Email { get; set; } = string.Empty;

    [Required(ErrorMessage = "Zadejte datum narození.")]
    [MinimumAge(AgePolicy.MinimumAge, ErrorMessage = "Uživatel musí mít alespoň {1} let.")]
    [DataType(DataType.Date)]
    [Display(Name = "Datum narození")]
    public DateTime? DateOfBirth { get; set; }

    [Required(ErrorMessage = "Zadejte heslo.")]
    [DataType(DataType.Password)]
    [Display(Name = "Heslo")]
    public string Password { get; set; } = string.Empty;

    [DataType(DataType.Password)]
    [Compare(nameof(Password), ErrorMessage = "Hesla se neshodují.")]
    [Display(Name = "Heslo znovu")]
    public string? PasswordConfirm { get; set; }
}
