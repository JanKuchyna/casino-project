using Casino.Application.Common;
using Casino.Domain.Entities;
using Casino.Domain.Enums;
using Casino.Domain.Interfaces;

namespace Casino.Application.SportEvents;

public interface IGetSportEventsUseCase
{
    Task<IReadOnlyList<SportEvent>> GetActiveEventsAsync(CancellationToken cancellationToken = default);
    Task<IReadOnlyList<SportEvent>> GetBookmakerEventsAsync(string bookmakerId, CancellationToken cancellationToken = default);
}

public interface ICreateSportEventUseCase
{
    Task<OperationResult<SportEvent>> CreateAsync(string bookmakerId, string name, CancellationToken cancellationToken = default);
}

public interface IToggleSportEventActiveUseCase
{
    Task<OperationResult> SetActiveAsync(string bookmakerId, int sportEventId, bool isActive, CancellationToken cancellationToken = default);
}

public interface IDeleteSportEventUseCase
{
    Task<OperationResult> DeleteAsync(string bookmakerId, int sportEventId, CancellationToken cancellationToken = default);
}

public interface ISetOddUseCase
{
    Task<OperationResult> SetOddAsync(string bookmakerId, int sportEventId, BetType betType, decimal value, CancellationToken cancellationToken = default);
}

public interface ISettleSportEventUseCase
{
    Task<OperationResult<int>> SettleAsync(string bookmakerId, int sportEventId, bool isSuccess, CancellationToken cancellationToken = default);
}

public class GetSportEventsUseCase : IGetSportEventsUseCase
{
    private readonly ISportEventRepository _sportEventRepository;
    private readonly IOddRepository _oddRepository;

    public GetSportEventsUseCase(ISportEventRepository sportEventRepository, IOddRepository oddRepository)
    {
        _sportEventRepository = sportEventRepository;
        _oddRepository = oddRepository;
    }

    public Task<IReadOnlyList<SportEvent>> GetActiveEventsAsync(CancellationToken cancellationToken = default)
        => _sportEventRepository.GetActiveAsync(cancellationToken);

    public async Task<IReadOnlyList<SportEvent>> GetBookmakerEventsAsync(string bookmakerId, CancellationToken cancellationToken = default)
    {
        var events = await _sportEventRepository.GetByBookmakerAsync(bookmakerId, cancellationToken);
        foreach (var ev in events)
        {
            ev.Odds = (await _oddRepository.GetBySportEventAsync(ev.Id, cancellationToken)).ToList();
        }
        return events;
    }
}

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
            Result = false
        };

        await _sportEventRepository.AddAsync(sportEvent, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return OperationResult<SportEvent>.Success(sportEvent);
    }
}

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

public class SettleSportEventUseCase : ISettleSportEventUseCase
{
    private readonly ISportEventRepository _sportEventRepository;
    private readonly ITicketRepository _ticketRepository;
    private readonly IWalletRepository _walletRepository;
    private readonly IWalletTransactionRepository _transactionRepository;
    private readonly IUnitOfWork _unitOfWork;

    public SettleSportEventUseCase(
        ISportEventRepository sportEventRepository,
        ITicketRepository ticketRepository,
        IWalletRepository walletRepository,
        IWalletTransactionRepository transactionRepository,
        IUnitOfWork unitOfWork)
    {
        _sportEventRepository = sportEventRepository;
        _ticketRepository = ticketRepository;
        _walletRepository = walletRepository;
        _transactionRepository = transactionRepository;
        _unitOfWork = unitOfWork;
    }

    public async Task<OperationResult<int>> SettleAsync(
        string bookmakerId,
        int sportEventId,
        bool isSuccess,
        CancellationToken cancellationToken = default)
    {
        var sportEvent = await _sportEventRepository.GetByIdAsync(sportEventId, cancellationToken);
        if (sportEvent is null)
            return OperationResult<int>.Failure("Událost nebyla nalezena.");

        if (sportEvent.BookmakerId != bookmakerId)
            return OperationResult<int>.Failure("Můžete vyhodnotit pouze své vlastní události.");

        sportEvent.Result = isSuccess;
        sportEvent.IsActive = false;
        _sportEventRepository.Update(sportEvent);

        var pendingTickets = await _ticketRepository.GetPendingBySportEventAsync(sportEventId, cancellationToken);
        var settledCount = 0;

        foreach (var ticket in pendingTickets)
        {
            var anyLost = false;
            var allFinished = true;

            foreach (var item in ticket.Items)
            {
                var ev = item.Odd.SportEvent;
                var isCurrentEvent = ev.Id == sportEventId;

                // Pokud jiná událost na AKO tiketu je stále aktivní, ještě není dohraná
                if (!isCurrentEvent && ev.IsActive)
                {
                    allFinished = false;
                    continue;
                }

                var evResult = isCurrentEvent ? isSuccess : ev.Result;
                if (!IsBetWinning(item.Odd.BetType, evResult))
                {
                    anyLost = true;
                    break;
                }
            }

            if (anyLost)
            {
                ticket.Status = TicketStatus.Lost;
                _ticketRepository.Update(ticket);
                settledCount++;
            }
            else if (allFinished)
            {
                ticket.Status = TicketStatus.Won;
                _ticketRepository.Update(ticket);
                settledCount++;

                var totalOdd = ticket.Items.Aggregate(1.0m, (acc, i) => acc * i.OddSnapshot);
                var payout = Math.Round(ticket.Stake * totalOdd, 2);

                var wallet = await _walletRepository.GetByUserIdAsync(ticket.UserId, cancellationToken);
                if (wallet is not null)
                {
                    wallet.Balance += payout;
                    _walletRepository.Update(wallet);

                    await _transactionRepository.AddAsync(new WalletTransaction
                    {
                        WalletId = wallet.Id,
                        Amount = payout,
                        Date = DateTime.UtcNow,
                        TransactionType = TransactionType.BetWin
                    }, cancellationToken);
                }
            }
        }

        await _unitOfWork.SaveChangesAsync(cancellationToken);
        return OperationResult<int>.Success(settledCount);
    }

    private static bool IsBetWinning(BetType betType, bool isSuccess) =>
        (isSuccess && betType == BetType.Home) ||
        (!isSuccess && betType != BetType.Home);
}