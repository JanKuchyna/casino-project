using Casino.Domain.Interfaces;

namespace Casino.Application.Wallet;

public class GetWalletUseCase : IGetWalletUseCase
{
    private readonly IWalletRepository _walletRepository;
    private readonly IWalletTransactionRepository _transactionRepository;
    private readonly IUnitOfWork _unitOfWork;

    public GetWalletUseCase(
        IWalletRepository walletRepository,
        IWalletTransactionRepository transactionRepository,
        IUnitOfWork unitOfWork)
    {
        _walletRepository = walletRepository;
        _transactionRepository = transactionRepository;
        _unitOfWork = unitOfWork;
    }

    public async Task<WalletOverviewDto?> GetByUserIdAsync(string userId, CancellationToken cancellationToken = default)
    {
        var wallet = await _walletRepository.GetByUserIdAsync(userId, cancellationToken);
        if (wallet is null)
        {
            wallet = new Domain.Entities.Wallet
            {
                UserId = userId,
                Balance = 0m
            };
            await _walletRepository.AddAsync(wallet, cancellationToken);
            await _unitOfWork.SaveChangesAsync(cancellationToken);
        }

        var transactions = await _transactionRepository.GetByWalletAsync(wallet.Id, cancellationToken);
        return new WalletOverviewDto(wallet.Id, wallet.Balance, transactions);
    }
}
