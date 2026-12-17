using Casino.Application.Common;
using Casino.Domain.Entities;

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
