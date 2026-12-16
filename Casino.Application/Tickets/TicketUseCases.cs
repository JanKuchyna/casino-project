using Casino.Application.Common;
using Casino.Domain.Entities;
using Casino.Domain.Enums;
using Casino.Domain.Interfaces;

namespace Casino.Application.Tickets;

public interface IPlaceTicketUseCase
{
    Task<OperationResult<Ticket>> PlaceAsync(string userId, IReadOnlyCollection<int> oddIds, decimal stake, CancellationToken cancellationToken = default);
}

public interface IGetTicketsUseCase
{
    Task<IReadOnlyList<Ticket>> GetUserTicketsAsync(string userId, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<Ticket>> GetBookmakerTicketsAsync(string bookmakerId, CancellationToken cancellationToken = default);
}

public class PlaceTicketUseCase : IPlaceTicketUseCase
{
    private readonly IOddRepository _oddRepository;
    private readonly ISportEventRepository _sportEventRepository;
    private readonly ITicketRepository _ticketRepository;
    private readonly IWalletRepository _walletRepository;
    private readonly IWalletTransactionRepository _transactionRepository;
    private readonly IUnitOfWork _unitOfWork;

    public PlaceTicketUseCase(
        IOddRepository oddRepository,
        ISportEventRepository sportEventRepository,
        ITicketRepository ticketRepository,
        IWalletRepository walletRepository,
        IWalletTransactionRepository transactionRepository,
        IUnitOfWork unitOfWork)
    {
        _oddRepository = oddRepository;
        _sportEventRepository = sportEventRepository;
        _ticketRepository = ticketRepository;
        _walletRepository = walletRepository;
        _transactionRepository = transactionRepository;
        _unitOfWork = unitOfWork;
    }

    public async Task<OperationResult<Ticket>> PlaceAsync(
        string userId,
        IReadOnlyCollection<int> oddIds,
        decimal stake,
        CancellationToken cancellationToken = default)
    {
        if (oddIds is null || oddIds.Count == 0)
            return OperationResult<Ticket>.Failure("Vyberte alespoň jeden kurz na tiket.");

        if (stake <= 0)
            return OperationResult<Ticket>.Failure("Vsazená částka musí být kladná.");

        var distinctOddIds = oddIds.Distinct().ToList();
        var selectedOdds = new List<Odd>();
        var usedEventIds = new HashSet<int>();
        string? primaryBookmakerId = null;

        foreach (var oddId in distinctOddIds)
        {
            var odd = await _oddRepository.GetByIdAsync(oddId, cancellationToken);
            if (odd is null)
                return OperationResult<Ticket>.Failure("Jeden z vybraných kurzů neexistuje.");

            if (!usedEventIds.Add(odd.SportEventId))
                return OperationResult<Ticket>.Failure("Na jeden tiket nelze vsadit více příležitostí ze stejného zápasu.");

            var sportEvent = await _sportEventRepository.GetByIdAsync(odd.SportEventId, cancellationToken);
            if (sportEvent is null || !sportEvent.IsActive)
                return OperationResult<Ticket>.Failure($"Na událost '{sportEvent?.Name ?? "?"}' již nelze sázet.");

            primaryBookmakerId ??= sportEvent.BookmakerId;
            selectedOdds.Add(odd);
        }

        var wallet = await _walletRepository.GetByUserIdAsync(userId, cancellationToken);
        if (wallet is null)
            return OperationResult<Ticket>.Failure("Peněženka nebyla nalezena.");

        if (wallet.Balance < stake)
            return OperationResult<Ticket>.Failure("Nedostatečný zůstatek v peněžence.");

        // 1. Stržení vkladu z peněženky
        wallet.Balance -= stake;
        _walletRepository.Update(wallet);

        await _transactionRepository.AddAsync(new WalletTransaction
        {
            WalletId = wallet.Id,
            Amount = -stake,
            Date = DateTime.UtcNow,
            TransactionType = TransactionType.BetStake
        }, cancellationToken);

        // 2. Vytvoření tiketu se zmrazenými kurzy
        var ticket = new Ticket
        {
            UserId = userId,
            BookmakerId = primaryBookmakerId!,
            PlacedAt = DateTime.UtcNow,
            Stake = stake,
            Status = TicketStatus.Pending,
            Items = selectedOdds.Select(o => new TicketItem
            {
                OddId = o.Id,
                OddSnapshot = o.Value
            }).ToList()
        };

        await _ticketRepository.AddAsync(ticket, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return OperationResult<Ticket>.Success(ticket);
    }
}

public class GetTicketsUseCase : IGetTicketsUseCase
{
    private readonly ITicketRepository _ticketRepository;

    public GetTicketsUseCase(ITicketRepository ticketRepository)
    {
        _ticketRepository = ticketRepository;
    }

    public Task<IReadOnlyList<Ticket>> GetUserTicketsAsync(string userId, CancellationToken cancellationToken = default)
        => _ticketRepository.GetByUserAsync(userId, cancellationToken);

    public Task<IReadOnlyList<Ticket>> GetBookmakerTicketsAsync(string bookmakerId, CancellationToken cancellationToken = default)
        => _ticketRepository.GetByBookmakerAsync(bookmakerId, cancellationToken);
}