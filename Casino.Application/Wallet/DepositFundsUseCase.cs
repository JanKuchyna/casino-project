using Casino.Application.Common;
using Casino.Domain.Entities;
using Casino.Domain.Enums;
using Casino.Domain.Interfaces;

namespace Casino.Application.Wallet;

public class DepositFundsUseCase : IDepositFundsUseCase
{
    private readonly IWalletRepository _walletRepository;
    private readonly IWalletTransactionRepository _transactionRepository;
    private readonly IUnitOfWork _unitOfWork;

    public DepositFundsUseCase(
        IWalletRepository walletRepository,
        IWalletTransactionRepository transactionRepository,
        IUnitOfWork unitOfWork)
    {
        _walletRepository = walletRepository;
        _transactionRepository = transactionRepository;
        _unitOfWork = unitOfWork;
    }

    public async Task<OperationResult<decimal>> DepositAsync(string userId, decimal amount, CancellationToken cancellationToken = default)
    {
        if (amount <= 0)
            return OperationResult<decimal>.Failure("Částka vkladu musí být kladná.");

        if (amount > 1_000_000)
            return OperationResult<decimal>.Failure("Maximální jednorázový vklad je 1 000 000 Kč.");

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

        wallet.Balance += amount;
        _walletRepository.Update(wallet);

        await _transactionRepository.AddAsync(new WalletTransaction
        {
            WalletId = wallet.Id,
            Amount = amount,
            Date = DateTime.UtcNow,
            TransactionType = TransactionType.Deposit
        }, cancellationToken);

        await _unitOfWork.SaveChangesAsync(cancellationToken);
        return OperationResult<decimal>.Success(wallet.Balance);
    }
}
