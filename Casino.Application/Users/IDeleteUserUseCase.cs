using Casino.Domain.Models;

namespace Casino.Application.Users;

public interface IDeleteUserUseCase
{
    Task<UserOperationResult> DeleteAsync(string id, CancellationToken cancellationToken = default);
}
