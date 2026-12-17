using Casino.Application.Common;
using Casino.Domain.Enums;

namespace Casino.Application.SportEvents;

public interface ISettleSportEventUseCase
{
    Task<OperationResult<int>> SettleAsync(string bookmakerId, int sportEventId, EventResult result, CancellationToken cancellationToken = default);
}
