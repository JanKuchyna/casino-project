using Casino.Domain.Models;

namespace Casino.Application.Users;

public interface IGetUserUseCase
{
    // null = uživatel neexistuje.
    Task<UserListItem?> GetAsync(string id, CancellationToken cancellationToken = default);
}
