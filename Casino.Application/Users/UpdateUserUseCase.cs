using Casino.Domain.Enums;
using Casino.Domain.Interfaces;
using Casino.Domain.Models;

namespace Casino.Application.Users;

// Úprava uživatele adminem: jméno, e-mail, blokace, nové heslo.
public class UpdateUserUseCase : IUpdateUserUseCase
{
    private readonly IUserReader _userReader;
    private readonly IUserEditor _userEditor;

    public UpdateUserUseCase(IUserReader userReader, IUserEditor userEditor)
    {
        _userReader = userReader;
        _userEditor = userEditor;
    }

    public async Task<UserOperationResult> UpdateAsync(string id, UserUpdate update, CancellationToken cancellationToken = default)
    {
        var user = await _userReader.FindByIdAsync(id, cancellationToken);
        if (user is null)
        {
            return UserOperationResult.NotFound();
        }

        // Admin účty se z admin panelu neupravují.
        if (user.Role == UserRole.Admin)
        {
            return UserOperationResult.Forbidden("Admin účet nelze upravovat.");
        }

        var normalized = update with
        {
            FirstName = update.FirstName.Trim(),
            LastName = update.LastName.Trim(),
            Email = update.Email.Trim(),
            NewPassword = string.IsNullOrEmpty(update.NewPassword) ? null : update.NewPassword
        };

        var errors = new List<string>();
        if (normalized.FirstName.Length == 0) errors.Add("Zadejte jméno.");
        if (normalized.LastName.Length == 0) errors.Add("Zadejte příjmení.");
        if (normalized.Email.Length == 0) errors.Add("Zadejte e-mail.");
        if (errors.Count > 0)
        {
            return UserOperationResult.Invalid(errors);
        }

        return await _userEditor.UpdateAsync(id, normalized, cancellationToken);
    }
}
