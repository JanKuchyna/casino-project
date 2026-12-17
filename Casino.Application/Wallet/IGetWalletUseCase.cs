using Casino.Domain.Entities;

namespace Casino.Application.Wallet;

public record WalletOverviewDto(int WalletId, decimal Balance, IReadOnlyList<WalletTransaction> Transactions);

public interface IGetWalletUseCase
{
    Task<WalletOverviewDto?> GetByUserIdAsync(string userId, CancellationToken cancellationToken = default);
}
