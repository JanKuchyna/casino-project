using Casino.Application.Common;

namespace Casino.Application.Wallet;

public interface IWithdrawFundsUseCase
{
    Task<OperationResult<decimal>> WithdrawAsync(string userId, decimal amount, CancellationToken cancellationToken = default);
}
