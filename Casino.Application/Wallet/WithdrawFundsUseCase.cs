using Casino.Application.Common;
using Casino.Domain.Entities;
using Casino.Domain.Enums;
using Casino.Domain.Interfaces;

namespace Casino.Application.Wallet;

public class WithdrawFundsUseCase : IWithdrawFundsUseCase
{
    private readonly IWalletRepository _walletRepository;
    private readonly IWalletTransactionRepository _transactionRepository;
    private readonly IUnitOfWork _unitOfWork;

    public WithdrawFundsUseCase(
        IWalletRepository walletRepository,
        IWalletTransactionRepository transactionRepository,
        IUnitOfWork unitOfWork)
    {
        _walletRepository = walletRepository;
        _transactionRepository = transactionRepository;
        _unitOfWork = unitOfWork;
    }

    public async Task<OperationResult<decimal>> WithdrawAsync(string userId, decimal amount, CancellationToken cancellationToken = default)
    {
        if (amount <= 0)
            return OperationResult<decimal>.Failure("Částka výběru musí být kladná.");

        var wallet = await _walletRepository.GetByUserIdAsync(userId, cancellationToken);
        if (wallet is null)
            return OperationResult<decimal>.Failure("Peněženka nebyla nalezena.");

        if (wallet.Balance < amount)
            return OperationResult<decimal>.Failure("Nedostatečný zůstatek v peněžence.");

        wallet.Balance -= amount;
        _walletRepository.Update(wallet);

        await _transactionRepository.AddAsync(new WalletTransaction
        {
            WalletId = wallet.Id,
            Amount = -amount,
            Date = DateTime.UtcNow,
            TransactionType = TransactionType.Withdrawal
        }, cancellationToken);

        await _unitOfWork.SaveChangesAsync(cancellationToken);
        return OperationResult<decimal>.Success(wallet.Balance);
    }
}