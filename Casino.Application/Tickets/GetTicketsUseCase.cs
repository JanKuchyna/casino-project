using Casino.Domain.Entities;
using Casino.Domain.Interfaces;

namespace Casino.Application.Tickets;

public class GetTicketsUseCase : IGetTicketsUseCase
{
    private readonly ITicketRepository _ticketRepository;

    public GetTicketsUseCase(ITicketRepository ticketRepository)
    {
        _ticketRepository = ticketRepository;
    }

    public Task<IReadOnlyList<Ticket>> GetUserTicketsAsync(string userId, CancellationToken cancellationToken = default)
        => _ticketRepository.GetByUserAsync(userId, cancellationToken);

    public Task<IReadOnlyList<Ticket>> GetBookmakerTicketsAsync(string bookmakerId, CancellationToken cancellationToken = default)
        => _ticketRepository.GetByBookmakerAsync(bookmakerId, cancellationToken);
}