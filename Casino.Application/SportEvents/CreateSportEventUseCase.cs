using Casino.Application.Common;
using Casino.Domain.Entities;
using Casino.Domain.Interfaces;

namespace Casino.Application.SportEvents;

public class CreateSportEventUseCase : ICreateSportEventUseCase
{
    private readonly ISportEventRepository _sportEventRepository;
    private readonly IUnitOfWork _unitOfWork;

    public CreateSportEventUseCase(ISportEventRepository sportEventRepository, IUnitOfWork unitOfWork)
    {
        _sportEventRepository = sportEventRepository;
        _unitOfWork = unitOfWork;
    }

    public async Task<OperationResult<SportEvent>> CreateAsync(
        string bookmakerId,
        string name,
        CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(name))
            return OperationResult<SportEvent>.Failure("Zadejte název sportovní události.");

        var sportEvent = new SportEvent
        {
            BookmakerId = bookmakerId,
            Name = name.Trim(),
            StartTime = DateTime.UtcNow,
            IsActive = false,
            Result = null
        };

        await _sportEventRepository.AddAsync(sportEvent, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return OperationResult<SportEvent>.Success(sportEvent);
    }
}
