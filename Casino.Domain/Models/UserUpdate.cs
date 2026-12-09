namespace Casino.Domain.Models;

// Změny uživatele z admin panelu. NewPassword = null → heslo se nemění.
// E-mail slouží zároveň jako přihlašovací jméno (UserName).
public record UserUpdate(
    string FirstName,
    string LastName,
    string Email,
    bool IsBlocked,
    string? NewPassword);
