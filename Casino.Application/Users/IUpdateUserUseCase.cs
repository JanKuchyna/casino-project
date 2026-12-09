using Casino.Domain.Models;

namespace Casino.Application.Users;

public interface IUpdateUserUseCase
{
    Task<UserOperationResult> UpdateAsync(string id, UserUpdate update, CancellationToken cancellationToken = default);
}
