using Casino.Application.Common;
using Casino.Domain.Interfaces;

namespace Casino.Application.SportEvents;

public class ToggleSportEventActiveUseCase : IToggleSportEventActiveUseCase
{
    private readonly ISportEventRepository _sportEventRepository;
    private readonly IOddRepository _oddRepository;
    private readonly IUnitOfWork _unitOfWork;

    public ToggleSportEventActiveUseCase(
        ISportEventRepository sportEventRepository,
        IOddRepository oddRepository,
        IUnitOfWork unitOfWork)
    {
        _sportEventRepository = sportEventRepository;
        _oddRepository = oddRepository;
        _unitOfWork = unitOfWork;
    }

    public async Task<OperationResult> SetActiveAsync(
        string bookmakerId,
        int sportEventId,
        bool isActive,
        CancellationToken cancellationToken = default)
    {
        var sportEvent = await _sportEventRepository.GetByIdAsync(sportEventId, cancellationToken);
        if (sportEvent is null)
            return OperationResult.Failure("Událost nebyla nalezena.");

        if (sportEvent.BookmakerId != bookmakerId)
            return OperationResult.Failure("Můžete spravovat pouze své vlastní události.");

        if (sportEvent.Result is not null)
            return OperationResult.Failure("Vyhodnocenou událost již nelze znovu aktivovat.");

        if (isActive)
        {
            var odds = await _oddRepository.GetBySportEventAsync(sportEventId, cancellationToken);
            if (odds.Count == 0)
                return OperationResult.Failure("Před aktivací události přidejte alespoň jeden kurz.");

            sportEvent.StartTime = DateTime.UtcNow;
        }

        sportEvent.IsActive = isActive;
        _sportEventRepository.Update(sportEvent);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
        return OperationResult.Success();
    }
}
