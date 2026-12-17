using Casino.Domain.Entities;
using Casino.Domain.Interfaces;

namespace Casino.Application.SportEvents;

public class GetSportEventsUseCase : IGetSportEventsUseCase
{
    private readonly ISportEventRepository _sportEventRepository;
    private readonly IOddRepository _oddRepository;

    public GetSportEventsUseCase(ISportEventRepository sportEventRepository, IOddRepository oddRepository)
    {
        _sportEventRepository = sportEventRepository;
        _oddRepository = oddRepository;
    }

    public Task<IReadOnlyList<SportEvent>> GetActiveEventsAsync(CancellationToken cancellationToken = default)
        => _sportEventRepository.GetActiveAsync(cancellationToken);

    public async Task<IReadOnlyList<SportEvent>> GetBookmakerEventsAsync(string bookmakerId, CancellationToken cancellationToken = default)
    {
        var events = await _sportEventRepository.GetByBookmakerAsync(bookmakerId, cancellationToken);
        foreach (var ev in events)
        {
            ev.Odds = (await _oddRepository.GetBySportEventAsync(ev.Id, cancellationToken)).ToList();
        }
        return events;
    }
}
