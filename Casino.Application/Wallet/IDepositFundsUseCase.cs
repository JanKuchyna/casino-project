using Casino.Application.Common;

namespace Casino.Application.Wallet;

public interface IDepositFundsUseCase
{
    Task<OperationResult<decimal>> DepositAsync(string userId, decimal amount, CancellationToken cancellationToken = default);
}
