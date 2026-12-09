using Casino.Domain.Interfaces;
using Casino.Domain.Models;
using Casino.Infrastructure.Data;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace Casino.Infrastructure.Identity;

public class UserEditor : IUserEditor
{
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly CasinoDbContext _context;

    public UserEditor(UserManager<ApplicationUser> userManager, CasinoDbContext context)
    {
        _userManager = userManager;
        _context = context;
    }

    public async Task<UserOperationResult> UpdateAsync(string id, UserUpdate update, CancellationToken cancellationToken = default)
    {
        var user = await _userManager.FindByIdAsync(id);
        if (user is null)
        {
            return UserOperationResult.NotFound();
        }

        // Údaje i heslo se změní buď všechny, nebo žádné (např. při slabém heslu se neuloží ani jméno).
        await using var transaction = await _context.Database.BeginTransactionAsync(cancellationToken);

        user.FirstName = update.FirstName;
        user.LastName = update.LastName;
        user.IsBlocked = update.IsBlocked;
        user.Email = update.Email;
        user.UserName = update.Email; // e-mail je zároveň přihlašovací jméno

        // UpdateAsync zvaliduje e-mail (formát, unikátnost) a přepočítá normalizované sloupce.
        var result = await _userManager.UpdateAsync(user);
        if (!result.Succeeded)
        {
            return Failure(result);
        }

        if (update.NewPassword is not null)
        {
            // Bez tokenu pro reset hesla (Identity tu nemá token providery): odebrat staré + přidat nové.
            // AddPasswordAsync zvaliduje heslo podle pravidel z AddIdentityCore.
            result = await _userManager.RemovePasswordAsync(user);
            if (result.Succeeded)
            {
                result = await _userManager.AddPasswordAsync(user, update.NewPassword);
            }

            if (!result.Succeeded)
            {
                return Failure(result);
            }
        }

        await transaction.CommitAsync(cancellationToken);

        return UserOperationResult.Success(
            new UserListItem(user.Id, user.FirstName, user.LastName, user.Email!, user.Role, user.IsBlocked));
    }

    public async Task<UserOperationResult> DeleteAsync(string id, CancellationToken cancellationToken = default)
    {
        var user = await _userManager.FindByIdAsync(id);
        if (user is null)
        {
            return UserOperationResult.NotFound();
        }

        // Peněženka a její transakce se smažou kaskádou (CasinoDbContext: OnDelete Cascade).
        var result = await _userManager.DeleteAsync(user);
        return result.Succeeded ? UserOperationResult.Success() : Failure(result);
    }

    public async Task<bool> HasRelatedRecordsAsync(string id, CancellationToken cancellationToken = default)
    {
        return await _context.Tickets.AnyAsync(t => t.UserId == id || t.BookmakerId == id, cancellationToken)
            || await _context.SportEvents.AnyAsync(e => e.BookmakerId == id, cancellationToken);
    }

    private UserOperationResult Failure(IdentityResult result) =>
        UserOperationResult.Invalid(IdentityErrorTranslator.Translate(result.Errors, _userManager.Options));
}
