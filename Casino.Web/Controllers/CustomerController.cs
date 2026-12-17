using System.Security.Claims;
using Casino.Application.CasinoGames;
using Casino.Application.Tickets;
using Casino.Application.Wallet;
using Casino.Domain.Enums;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Casino.Web.Controllers;

[Authorize(Roles = nameof(UserRole.Customer))]
[Route("customer")]
public class CustomerController : Controller
{
    private readonly IDepositFundsUseCase _depositUseCase;
    private readonly IWithdrawFundsUseCase _withdrawUseCase;
    private readonly IPlaceTicketUseCase _placeTicketUseCase;
    private readonly IPlayCasinoGameUseCase _playCasinoGameUseCase;

    public CustomerController(
        IDepositFundsUseCase depositUseCase,
        IWithdrawFundsUseCase withdrawUseCase,
        IPlaceTicketUseCase placeTicketUseCase,
        IPlayCasinoGameUseCase playCasinoGameUseCase)
    {
        _depositUseCase = depositUseCase;
        _withdrawUseCase = withdrawUseCase;
        _placeTicketUseCase = placeTicketUseCase;
        _playCasinoGameUseCase = playCasinoGameUseCase;
    }

    private string CurrentUserId => User.FindFirstValue(ClaimTypes.NameIdentifier)!;

    [HttpPost("wallet/deposit")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Deposit(decimal amount, CancellationToken cancellationToken)
    {
        var result = await _depositUseCase.DepositAsync(CurrentUserId, amount, cancellationToken);
        TempData[result.Succeeded ? "Success" : "Error"] = result.Succeeded
            ? $"Na účet bylo vloženo {amount:N2} Kč."
            : result.Error;

        return RedirectToAction("Index", "Home");
    }

    [HttpPost("wallet/withdraw")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Withdraw(decimal amount, CancellationToken cancellationToken)
    {
        var result = await _withdrawUseCase.WithdrawAsync(CurrentUserId, amount, cancellationToken);
        TempData[result.Succeeded ? "Success" : "Error"] = result.Succeeded
            ? $"Z účtu bylo vybráno {amount:N2} Kč."
            : result.Error;

        return RedirectToAction("Index", "Home");
    }

    [HttpPost("tickets/place")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> PlaceTicket(List<int> oddIds, decimal stake, CancellationToken cancellationToken)
    {
        var result = await _placeTicketUseCase.PlaceAsync(CurrentUserId, oddIds, stake, cancellationToken);
        TempData[result.Succeeded ? "Success" : "Error"] = result.Succeeded
            ? $"Tiket #{result.Data!.Id} za {stake:N2} Kč byl úspěšně podán!"
            : result.Error;

        return RedirectToAction("Index", "Home");
    }

    [HttpPost("casino/play")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> PlayCasino(int gameId, decimal stake, CancellationToken cancellationToken)
    {
        var result = await _playCasinoGameUseCase.PlayAsync(CurrentUserId, gameId, stake, cancellationToken);
        if (!result.Succeeded)
        {
            TempData["Error"] = result.Error;
        }
        else if (result.Data!.IsWin)
        {
            TempData["Success"] = $"Výhra ve hře {result.Data.GameName}! Vyhráli jste {result.Data.Payout:N2} Kč.";
        }
        else
        {
            TempData["Error"] = $"Bohužel, ve hře {result.Data.GameName} jste tentokrát nevyhráli. Zkuste to znovu!";
        }

        return RedirectToAction("Index", "Home");
    }
}