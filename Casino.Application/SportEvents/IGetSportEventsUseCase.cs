using Casino.Domain.Entities;

namespace Casino.Application.SportEvents;

public interface IGetSportEventsUseCase
{
    Task<IReadOnlyList<SportEvent>> GetActiveEventsAsync(CancellationToken cancellationToken = default);
    Task<IReadOnlyList<SportEvent>> GetBookmakerEventsAsync(string bookmakerId, CancellationToken cancellationToken = default);
}
