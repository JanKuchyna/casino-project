using Casino.Application.Common;
using Casino.Domain.Entities;
using Casino.Domain.Enums;
using Casino.Domain.Interfaces;

namespace Casino.Application.SportEvents;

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
        EventResult result,
        CancellationToken cancellationToken = default)
    {
        var sportEvent = await _sportEventRepository.GetByIdAsync(sportEventId, cancellationToken);
        if (sportEvent is null)
            return OperationResult<int>.Failure("Událost nebyla nalezena.");

        if (sportEvent.BookmakerId != bookmakerId)
            return OperationResult<int>.Failure("Můžete vyhodnotit pouze své vlastní události.");

        if (sportEvent.Result is not null)
            return OperationResult<int>.Failure("Tato událost už byla vyhodnocena.");

        sportEvent.Result = result;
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
                var evResult = ev.Id == sportEventId ? result : ev.Result;

                if (evResult is null)
                {
                    allFinished = false;
                    continue;
                }

                if (!IsBetWinning(item.Odd.BetType, evResult.Value))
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

    private static bool IsBetWinning(BetType betType, EventResult result) =>
        (result == EventResult.Success && betType == BetType.Home) ||
        (result == EventResult.Lose && betType != BetType.Home);
}