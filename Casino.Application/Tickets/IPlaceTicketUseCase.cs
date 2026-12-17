using Casino.Application.Common;
using Casino.Domain.Entities;

namespace Casino.Application.Tickets;

public interface IPlaceTicketUseCase
{
    Task<OperationResult<Ticket>> PlaceAsync(string userId, IReadOnlyCollection<int> oddIds, decimal stake, CancellationToken cancellationToken = default);
}
