namespace Casino.Domain.Models;

// Změny uživatele z admin panelu. Heslo (hash) admin měnit nesmí, proto tu záměrně není.
// E-mail slouží zároveň jako přihlašovací jméno (UserName).
public record UserUpdate(
    string FirstName,
    string LastName,
    string Email,
    bool IsBlocked);
