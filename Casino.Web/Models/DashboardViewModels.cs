using Casino.Application.Wallet;
using Casino.Domain.Entities;

namespace Casino.Web.Models;

public class BookmakerDashboardViewModel
{
    public IReadOnlyList<SportEvent> Events { get; set; } = Array.Empty<SportEvent>();
    public IReadOnlyList<Ticket> Tickets { get; set; } = Array.Empty<Ticket>();
}

public class CustomerDashboardViewModel
{
    public WalletOverviewDto Wallet { get; set; } = new(0, 0, Array.Empty<WalletTransaction>());
    public IReadOnlyList<SportEvent> ActiveEvents { get; set; } = Array.Empty<SportEvent>();
    public IReadOnlyList<Ticket> MyTickets { get; set; } = Array.Empty<Ticket>();
    public IReadOnlyList<CasinoGame> CasinoGames { get; set; } = Array.Empty<CasinoGame>();
}