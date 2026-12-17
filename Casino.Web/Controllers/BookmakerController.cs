using System.Security.Claims;
using Casino.Application.SportEvents;
using Casino.Domain.Enums;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Casino.Web.Controllers;

[Authorize(Roles = nameof(UserRole.Bookmaker))]
[Route("bookmaker")]
public class BookmakerController : Controller
{
    private readonly ICreateSportEventUseCase _createEventUseCase;
    private readonly IToggleSportEventActiveUseCase _toggleActiveUseCase;
    private readonly IDeleteSportEventUseCase _deleteEventUseCase;
    private readonly ISetOddUseCase _setOddUseCase;
    private readonly ISettleSportEventUseCase _settleEventUseCase;

    public BookmakerController(
        ICreateSportEventUseCase createEventUseCase,
        IToggleSportEventActiveUseCase toggleActiveUseCase,
        IDeleteSportEventUseCase deleteEventUseCase,
        ISetOddUseCase setOddUseCase,
        ISettleSportEventUseCase settleEventUseCase)
    {
        _createEventUseCase = createEventUseCase;
        _toggleActiveUseCase = toggleActiveUseCase;
        _deleteEventUseCase = deleteEventUseCase;
        _setOddUseCase = setOddUseCase;
        _settleEventUseCase = settleEventUseCase;
    }

    private string CurrentUserId => User.FindFirstValue(ClaimTypes.NameIdentifier)!;

    [HttpPost("events/create")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> CreateEvent(string name, CancellationToken cancellationToken)
    {
        var result = await _createEventUseCase.CreateAsync(CurrentUserId, name, cancellationToken);
        TempData[result.Succeeded ? "Success" : "Error"] = result.Succeeded
            ? "Sportovní událost byla vytvořena (neaktivní). Přidejte kurzy a zaktivujte ji."
            : result.Error;

        return RedirectToAction("Index", "Home");
    }

    [HttpPost("events/{id:int}/toggle")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ToggleActive(int id, bool isActive, CancellationToken cancellationToken)
    {
        var result = await _toggleActiveUseCase.SetActiveAsync(CurrentUserId, id, isActive, cancellationToken);
        TempData[result.Succeeded ? "Success" : "Error"] = result.Succeeded
            ? (isActive ? "Událost byla zaktivována (čas startu uložen)." : "Událost byla pozastavena.")
            : result.Error;

        return RedirectToAction("Index", "Home");
    }

    [HttpPost("events/{id:int}/delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteEvent(int id, CancellationToken cancellationToken)
    {
        var result = await _deleteEventUseCase.DeleteAsync(CurrentUserId, id, cancellationToken);
        TempData[result.Succeeded ? "Success" : "Error"] = result.Succeeded
            ? "Událost byla smazána."
            : result.Error;

        return RedirectToAction("Index", "Home");
    }

    [HttpPost("events/{id:int}/odds")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> SetOdd(int id, BetType betType, decimal value, CancellationToken cancellationToken)
    {
        var result = await _setOddUseCase.SetOddAsync(CurrentUserId, id, betType, value, cancellationToken);
        TempData[result.Succeeded ? "Success" : "Error"] = result.Succeeded
            ? $"Kurz ({betType}) byl uložen."
            : result.Error;

        return RedirectToAction("Index", "Home");
    }

    [HttpPost("events/{id:int}/settle")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> SettleEvent(int id, EventResult resultValue, CancellationToken cancellationToken)
    {
        var result = await _settleEventUseCase.SettleAsync(CurrentUserId, id, resultValue, cancellationToken);
        TempData[result.Succeeded ? "Success" : "Error"] = result.Succeeded
            ? $"Událost vyhodnocena ({resultValue}). Vyhodnoceno tiketů: {result.Data}."
            : result.Error;

        return RedirectToAction("Index", "Home");
    }
}