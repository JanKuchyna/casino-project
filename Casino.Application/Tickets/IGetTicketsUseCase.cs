using Casino.Domain.Entities;

namespace Casino.Application.Tickets;

public interface IGetTicketsUseCase
{
    Task<IReadOnlyList<Ticket>> GetUserTicketsAsync(string userId, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<Ticket>> GetBookmakerTicketsAsync(string bookmakerId, CancellationToken cancellationToken = default);
}
