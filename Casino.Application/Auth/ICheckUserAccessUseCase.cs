namespace Casino.Application.Auth;

public interface ICheckUserAccessUseCase
{
    // Smí přihlášený uživatel dál používat aplikaci? False, když byl mezitím zablokován nebo smazán.
    Task<bool> CanAccessAsync(string userId, CancellationToken cancellationToken = default);
}
