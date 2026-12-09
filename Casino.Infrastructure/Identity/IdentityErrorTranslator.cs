using Microsoft.AspNetCore.Identity;

namespace Casino.Infrastructure.Identity;

// Překlad chyb ASP.NET Identity do češtiny (sdílí registrace i úpravy uživatelů v adminu).
internal static class IdentityErrorTranslator
{
    public static IReadOnlyList<string> Translate(IEnumerable<IdentityError> errors, IdentityOptions options)
    {
        return errors.Select(error => Translate(error, options)).Distinct().ToList();
    }

    public static string Translate(IdentityError error, IdentityOptions options) => error.Code switch
    {
        nameof(IdentityErrorDescriber.DuplicateEmail) or nameof(IdentityErrorDescriber.DuplicateUserName)
            => "Účet s tímto e-mailem už existuje.",
        nameof(IdentityErrorDescriber.InvalidEmail) or nameof(IdentityErrorDescriber.InvalidUserName)
            => "Neplatný e-mail.",
        nameof(IdentityErrorDescriber.PasswordTooShort)
            => $"Heslo musí mít alespoň {options.Password.RequiredLength} znaky.",
        nameof(IdentityErrorDescriber.PasswordRequiresDigit)
            => "Heslo musí obsahovat alespoň jednu číslici.",
        _ => error.Description
    };
}
