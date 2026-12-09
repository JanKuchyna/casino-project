using Casino.Domain.Models;

namespace Casino.Application.Users;

public interface ICreateUserUseCase
{
    Task<UserOperationResult> CreateAsync(UserCreate create, CancellationToken cancellationToken = default);
}
