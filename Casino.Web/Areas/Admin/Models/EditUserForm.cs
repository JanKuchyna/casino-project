using System.ComponentModel.DataAnnotations;
using Casino.Domain.Models;

namespace Casino.Web.Areas.Admin.Models;

// Formulář „Úprava uživatele“ v admin panelu (POST /admin/users/{id}/edit, pole s prefixem EditForm.).
// Heslo tu záměrně není – admin nesmí měnit hash hesla uživatele.
public class EditUserForm
{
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

    [Display(Name = "Účet zablokován")]
    public bool IsBlocked { get; set; }

    public static EditUserForm From(UserListItem user) => new()
    {
        FirstName = user.FirstName,
        LastName = user.LastName,
        Email = user.Email,
        IsBlocked = user.IsBlocked
    };
}
