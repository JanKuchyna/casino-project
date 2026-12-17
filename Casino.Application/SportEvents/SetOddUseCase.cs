using Casino.Application.Common;
using Casino.Domain.Entities;
using Casino.Domain.Enums;
using Casino.Domain.Interfaces;

namespace Casino.Application.SportEvents;

public class SetOddUseCase : ISetOddUseCase
{
    private readonly ISportEventRepository _sportEventRepository;
    private readonly IOddRepository _oddRepository;
    private readonly IUnitOfWork _unitOfWork;

    public SetOddUseCase(
        ISportEventRepository sportEventRepository,
        IOddRepository oddRepository,
        IUnitOfWork unitOfWork)
    {
        _sportEventRepository = sportEventRepository;
        _oddRepository = oddRepository;
        _unitOfWork = unitOfWork;
    }

    public async Task<OperationResult> SetOddAsync(
        string bookmakerId,
        int sportEventId,
        BetType betType,
        decimal value,
        CancellationToken cancellationToken = default)
    {
        if (value <= 1.00m)
            return OperationResult.Failure("Kurz musí být větší než 1.00.");

        var sportEvent = await _sportEventRepository.GetByIdAsync(sportEventId, cancellationToken);
        if (sportEvent is null)
            return OperationResult.Failure("Událost nebyla nalezena.");

        if (sportEvent.BookmakerId != bookmakerId)
            return OperationResult.Failure("Můžete upravovat kurzy pouze u svých událostí.");

        if (sportEvent.Result is not null)
            return OperationResult.Failure("U vyhodnocené události nelze měnit kurzy.");

        await _oddRepository.AddAsync(new Odd
        {
            SportEventId = sportEventId,
            BetType = betType,
            Value = Math.Round(value, 2)
        }, cancellationToken);

        await _unitOfWork.SaveChangesAsync(cancellationToken);
        return OperationResult.Success();
    }
}
