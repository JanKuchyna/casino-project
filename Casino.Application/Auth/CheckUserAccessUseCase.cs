using Casino.Domain.Interfaces;

namespace Casino.Application.Auth;

// Kontrola při každém požadavku (BlockedUserFilter ve Web): přihlášení ověřuje blokaci jen jednou,
// tady se hlídá i uživatel, kterého admin zablokoval / smazal až během jeho přihlášení.
public class CheckUserAccessUseCase : ICheckUserAccessUseCase
{
    private readonly IUserReader _userReader;

    public CheckUserAccessUseCase(IUserReader userReader)
    {
        _userReader = userReader;
    }

    public async Task<bool> CanAccessAsync(string userId, CancellationToken cancellationToken = default)
    {
        var user = await _userReader.FindByIdAsync(userId, cancellationToken);
        return user is { IsBlocked: false };
    }
}
