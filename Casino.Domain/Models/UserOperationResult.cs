namespace Casino.Domain.Models;

public enum UserOperationStatus
{
    Success,
    NotFound,   // uživatel neexistuje
    Forbidden,  // operace není nad tímto účtem povolená (např. admin)
    Conflict,   // operaci brání související data (např. tikety)
    Invalid     // neplatná data (validace, duplicitní e-mail, slabé heslo…)
}

// Výsledek úpravy / smazání uživatele. User je vyplněný u úspěšné úpravy.
public record UserOperationResult(UserOperationStatus Status, IReadOnlyList<string> Errors, UserListItem? User = null)
{
    public bool Succeeded => Status == UserOperationStatus.Success;

    public static UserOperationResult Success(UserListItem? user = null) => new(UserOperationStatus.Success, [], user);
    public static UserOperationResult NotFound() => new(UserOperationStatus.NotFound, ["Uživatel nebyl nalezen."]);
    public static UserOperationResult Forbidden(string error) => new(UserOperationStatus.Forbidden, [error]);
    public static UserOperationResult Conflict(string error) => new(UserOperationStatus.Conflict, [error]);
    public static UserOperationResult Invalid(params string[] errors) => new(UserOperationStatus.Invalid, errors);
    public static UserOperationResult Invalid(IReadOnlyList<string> errors) => new(UserOperationStatus.Invalid, errors);
}
