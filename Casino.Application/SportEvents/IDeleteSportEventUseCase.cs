using Casino.Application.Common;

namespace Casino.Application.SportEvents;

public interface IDeleteSportEventUseCase
{
    Task<OperationResult> DeleteAsync(string bookmakerId, int sportEventId, CancellationToken cancellationToken = default);
}
