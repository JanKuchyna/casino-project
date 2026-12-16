using Casino.Application.Common;
using Casino.Domain.Entities;
using Casino.Domain.Enums;
using Casino.Domain.Interfaces;

namespace Casino.Application.CasinoGames;

public record CasinoPlayResultDto(bool IsWin, decimal Payout, decimal NewBalance, string GameName);

public interface IGetCasinoGamesUseCase
{
    Task<IReadOnlyList<CasinoGame>> GetAllAsync(CancellationToken cancellationToken = default);
}

public interface IPlayCasinoGameUseCase
{
    Task<OperationResult<CasinoPlayResultDto>> PlayAsync(string userId, int gameId, decimal stake, CancellationToken cancellationToken = default);
}

public class GetCasinoGamesUseCase : IGetCasinoGamesUseCase
{
    private readonly ICasinoGameRepository _gameRepository;

    public GetCasinoGamesUseCase(ICasinoGameRepository gameRepository)
    {
        _gameRepository = gameRepository;
    }

    public Task<IReadOnlyList<CasinoGame>> GetAllAsync(CancellationToken cancellationToken = default)
        => _gameRepository.GetAllAsync(cancellationToken);
}

public class PlayCasinoGameUseCase : IPlayCasinoGameUseCase
{
    private readonly ICasinoGameRepository _gameRepository;
    private readonly IWalletRepository _walletRepository;
    private readonly IWalletTransactionRepository _transactionRepository;
    private readonly IUnitOfWork _unitOfWork;

    public PlayCasinoGameUseCase(
        ICasinoGameRepository gameRepository,
        IWalletRepository walletRepository,
        IWalletTransactionRepository transactionRepository,
        IUnitOfWork unitOfWork)
    {
        _gameRepository = gameRepository;
        _walletRepository = walletRepository;
        _transactionRepository = transactionRepository;
        _unitOfWork = unitOfWork;
    }

    public async Task<OperationResult<CasinoPlayResultDto>> PlayAsync(
        string userId,
        int gameId,
        decimal stake,
        CancellationToken cancellationToken = default)
    {
        if (stake <= 0)
            return OperationResult<CasinoPlayResultDto>.Failure("Sázka musí být kladná.");

        var game = await _gameRepository.GetByIdAsync(gameId, cancellationToken);
        if (game is null)
            return OperationResult<CasinoPlayResultDto>.Failure("Vybraná hra neexistuje.");

        var wallet = await _walletRepository.GetByUserIdAsync(userId, cancellationToken);
        if (wallet is null)
            return OperationResult<CasinoPlayResultDto>.Failure("Peněženka nebyla nalezena.");

        if (wallet.Balance < stake)
            return OperationResult<CasinoPlayResultDto>.Failure("Nedostatečný zůstatek v peněžence.");

        // 1. Stržení sázky
        wallet.Balance -= stake;
        await _transactionRepository.AddAsync(new WalletTransaction
        {
            WalletId = wallet.Id,
            Amount = -stake,
            Date = DateTime.UtcNow,
            TransactionType = TransactionType.CasinoStake
        }, cancellationToken);

        // 2. Vyhodnocení podle WinRate (0–100 %)
        var roll = (decimal)(Random.Shared.NextDouble() * 100.0);
        var isWin = roll < game.WinRate;
        decimal payout = 0m;

        if (isWin)
        {
            // Výplatní násobek odvozený od pravděpodobnosti (s mírnou výhodou kasina, min. 1.2x)
            var multiplier = game.WinRate > 0 ? Math.Max(1.20m, Math.Round(95m / game.WinRate, 2)) : 2.0m;
            payout = Math.Round(stake * multiplier, 2);
            wallet.Balance += payout;

            await _transactionRepository.AddAsync(new WalletTransaction
            {
                WalletId = wallet.Id,
                Amount = payout,
                Date = DateTime.UtcNow,
                TransactionType = TransactionType.CasinoWin
            }, cancellationToken);
        }

        _walletRepository.Update(wallet);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return OperationResult<CasinoPlayResultDto>.Success(
            new CasinoPlayResultDto(isWin, payout, wallet.Balance, game.Name));
    }
}