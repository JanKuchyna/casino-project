using Casino.Domain.Enums;
using Casino.Domain.Interfaces;
using Casino.Domain.Models;

namespace Casino.Application.Users;

// Smazání uživatele adminem.
public class DeleteUserUseCase : IDeleteUserUseCase
{
    private readonly IUserReader _userReader;
    private readonly IUserEditor _userEditor;

    public DeleteUserUseCase(IUserReader userReader, IUserEditor userEditor)
    {
        _userReader = userReader;
        _userEditor = userEditor;
    }

    public async Task<UserOperationResult> DeleteAsync(string id, CancellationToken cancellationToken = default)
    {
        var user = await _userReader.FindByIdAsync(id, cancellationToken);
        if (user is null)
        {
            return UserOperationResult.NotFound();
        }

        if (user.Role == UserRole.Admin)
        {
            return UserOperationResult.Forbidden("Admin účet nelze smazat.");
        }

        // Tikety a události musí zůstat kvůli historii sázek a vyúčtování.
        if (await _userEditor.HasRelatedRecordsAsync(id, cancellationToken))
        {
            return UserOperationResult.Conflict(
                "Uživatel má tikety nebo spravuje sportovní události, proto ho nelze smazat. Místo toho ho zablokujte.");
        }

        return await _userEditor.DeleteAsync(id, cancellationToken);
    }
}
