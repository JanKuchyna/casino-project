using Casino.Application.Common;
using Casino.Domain.Entities;
using Casino.Domain.Enums;
using Casino.Domain.Interfaces;

namespace Casino.Application.Wallet;

public record WalletOverviewDto(int WalletId, decimal Balance, IReadOnlyList<WalletTransaction> Transactions);

public interface IGetWalletUseCase
{
    Task<WalletOverviewDto?> GetByUserIdAsync(string userId, CancellationToken cancellationToken = default);
}

public interface IDepositFundsUseCase
{
    Task<OperationResult<decimal>> DepositAsync(string userId, decimal amount, CancellationToken cancellationToken = default);
}

public interface IWithdrawFundsUseCase
{
    Task<OperationResult<decimal>> WithdrawAsync(string userId, decimal amount, CancellationToken cancellationToken = default);
}

public class GetWalletUseCase : IGetWalletUseCase
{
    private readonly IWalletRepository _walletRepository;
    private readonly IWalletTransactionRepository _transactionRepository;

    public GetWalletUseCase(IWalletRepository walletRepository, IWalletTransactionRepository transactionRepository)
    {
        _walletRepository = walletRepository;
        _transactionRepository = transactionRepository;
    }

    public async Task<WalletOverviewDto?> GetByUserIdAsync(string userId, CancellationToken cancellationToken = default)
    {
        var wallet = await _walletRepository.GetByUserIdAsync(userId, cancellationToken);
        if (wallet is null) return null;

        var transactions = await _transactionRepository.GetByWalletAsync(wallet.Id, cancellationToken);
        return new WalletOverviewDto(wallet.Id, wallet.Balance, transactions);
    }
}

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
            return OperationResult<decimal>.Failure("Peněženka nebyla nalezena.");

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