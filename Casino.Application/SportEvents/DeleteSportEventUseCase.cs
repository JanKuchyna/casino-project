using Casino.Application.Common;
using Casino.Domain.Interfaces;

namespace Casino.Application.SportEvents;

public class DeleteSportEventUseCase : IDeleteSportEventUseCase
{
    private readonly ISportEventRepository _sportEventRepository;
    private readonly ITicketRepository _ticketRepository;
    private readonly IUnitOfWork _unitOfWork;

    public DeleteSportEventUseCase(
        ISportEventRepository sportEventRepository,
        ITicketRepository ticketRepository,
        IUnitOfWork unitOfWork)
    {
        _sportEventRepository = sportEventRepository;
        _ticketRepository = ticketRepository;
        _unitOfWork = unitOfWork;
    }

    public async Task<OperationResult> DeleteAsync(string bookmakerId, int sportEventId, CancellationToken cancellationToken = default)
    {
        var sportEvent = await _sportEventRepository.GetByIdAsync(sportEventId, cancellationToken);
        if (sportEvent is null)
            return OperationResult.Failure("Událost nebyla nalezena.");

        if (sportEvent.BookmakerId != bookmakerId)
            return OperationResult.Failure("Můžete smazat pouze své vlastní události.");

        var tickets = await _ticketRepository.GetPendingBySportEventAsync(sportEventId, cancellationToken);
        if (tickets.Count > 0)
            return OperationResult.Failure("Událost už má vsazené tikety, nelze ji smazat (použijte Pozastavit).");

        try
        {
            _sportEventRepository.Delete(sportEvent);
            await _unitOfWork.SaveChangesAsync(cancellationToken);
            return OperationResult.Success();
        }
        catch
        {
            return OperationResult.Failure("Událost nelze smazat, protože už na ni existují historické sázky.");
        }
    }
}
