using Casino.Application.Common;
using Casino.Domain.Enums;

namespace Casino.Application.SportEvents;

public interface ISetOddUseCase
{
    Task<OperationResult> SetOddAsync(string bookmakerId, int sportEventId, BetType betType, decimal value, CancellationToken cancellationToken = default);
}
