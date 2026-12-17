using Casino.Domain.Interfaces;
using Casino.Domain.Models;

namespace Casino.Application.Users;

// Detail jednoho uživatele (boční panel admin dashboardu).
public class GetUserUseCase : IGetUserUseCase
{
    private readonly IUserReader _userReader;

    public GetUserUseCase(IUserReader userReader)
    {
        _userReader = userReader;
    }

    public Task<UserListItem?> GetAsync(string id, CancellationToken cancellationToken = default)
    {
        return _userReader.FindByIdAsync(id, cancellationToken);
    }
}
