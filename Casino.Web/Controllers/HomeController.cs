using System.Diagnostics;
using System.Security.Claims;
using Casino.Application.CasinoGames;
using Casino.Application.SportEvents;
using Casino.Application.Tickets;
using Casino.Application.Wallet;
using Casino.Domain.Enums;
using Casino.Web.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Casino.Web.Controllers;

public class HomeController : Controller
{
    private readonly IGetSportEventsUseCase _getSportEventsUseCase;
    private readonly IGetTicketsUseCase _getTicketsUseCase;
    private readonly IGetWalletUseCase _getWalletUseCase;
    private readonly IGetCasinoGamesUseCase _getCasinoGamesUseCase;

    public HomeController(
        IGetSportEventsUseCase getSportEventsUseCase,
        IGetTicketsUseCase getTicketsUseCase,
        IGetWalletUseCase getWalletUseCase,
        IGetCasinoGamesUseCase getCasinoGamesUseCase)
    {
        _getSportEventsUseCase = getSportEventsUseCase;
        _getTicketsUseCase = getTicketsUseCase;
        _getWalletUseCase = getWalletUseCase;
        _getCasinoGamesUseCase = getCasinoGamesUseCase;
    }

    // Hlavní obrazovka podle role přihlášeného uživatele. Admin panel je v Area „Admin“ (/admin/users).
    public async Task<IActionResult> Index(CancellationToken cancellationToken)
    {
        if (User.IsInRole(nameof(UserRole.Admin)))
        {
            return RedirectToAction("Index", "Users", new { area = "Admin" });
        }

        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier)!;

        if (User.IsInRole(nameof(UserRole.Bookmaker)))
        {
            var model = new BookmakerDashboardViewModel
            {
                Events = await _getSportEventsUseCase.GetBookmakerEventsAsync(userId, cancellationToken),
                Tickets = await _getTicketsUseCase.GetBookmakerTicketsAsync(userId, cancellationToken)
            };
            return View("Dashboard/Bookmaker", model);
        }

        var customerModel = new CustomerDashboardViewModel
        {
            Wallet = await _getWalletUseCase.GetByUserIdAsync(userId, cancellationToken)
                     ?? new WalletOverviewDto(0, 0, Array.Empty<Domain.Entities.WalletTransaction>()),
            ActiveEvents = await _getSportEventsUseCase.GetActiveEventsAsync(cancellationToken),
            MyTickets = await _getTicketsUseCase.GetUserTicketsAsync(userId, cancellationToken),
            CasinoGames = await _getCasinoGamesUseCase.GetAllAsync(cancellationToken)
        };
        return View("Dashboard/Customer", customerModel);
    }

    public IActionResult Privacy() => View();

    [AllowAnonymous]
    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
        => View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
}