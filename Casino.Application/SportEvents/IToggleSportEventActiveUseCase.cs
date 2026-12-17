using Casino.Application.Common;

namespace Casino.Application.SportEvents;

public interface IToggleSportEventActiveUseCase
{
    Task<OperationResult> SetActiveAsync(string bookmakerId, int sportEventId, bool isActive, CancellationToken cancellationToken = default);
}
