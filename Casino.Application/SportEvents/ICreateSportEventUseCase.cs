using Casino.Application.Common;
using Casino.Domain.Entities;

namespace Casino.Application.SportEvents;

public interface ICreateSportEventUseCase
{
    Task<OperationResult<SportEvent>> CreateAsync(string bookmakerId, string name, CancellationToken cancellationToken = default);
}
