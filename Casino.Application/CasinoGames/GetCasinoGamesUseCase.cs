using Casino.Domain.Entities;
using Casino.Domain.Interfaces;

namespace Casino.Application.CasinoGames;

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
