using Casino.Domain.Interfaces;
using Casino.Domain.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace Casino.Infrastructure.Identity;

public class UserReader : IUserReader
{
    private readonly UserManager<ApplicationUser> _userManager;

    public UserReader(UserManager<ApplicationUser> userManager)
    {
        _userManager = userManager;
    }

    public Task<UserListItem?> FindByIdAsync(string id, CancellationToken cancellationToken = default)
    {
        return _userManager.Users
            .Where(u => u.Id == id)
            .Select(u => new UserListItem(u.Id, u.FirstName, u.LastName, u.Email!, u.Role, u.IsBlocked))
            .FirstOrDefaultAsync(cancellationToken);
    }

    public Task<int> CountAsync(UserFilter filter, CancellationToken cancellationToken = default)
    {
        return ApplyFilter(_userManager.Users, filter).CountAsync(cancellationToken);
    }

    public async Task<IReadOnlyList<UserListItem>> GetAsync(UserFilter filter, int skip, int take, CancellationToken cancellationToken = default)
    {
        return await ApplyFilter(_userManager.Users, filter)
            .OrderBy(u => u.LastName)
            .ThenBy(u => u.FirstName)
            .ThenBy(u => u.Id) // stabilní pořadí, aby se záznamy mezi stránkami neopakovaly
            .Skip(skip)
            .Take(take)
            .Select(u => new UserListItem(u.Id, u.FirstName, u.LastName, u.Email!, u.Role, u.IsBlocked))
            .ToListAsync(cancellationToken);
    }

    // Textové filtry se překládají na SQL LIKE '%...%'; velikost písmen řeší collation databáze
    // (výchozí SQL Server collation je case-insensitive).
    private static IQueryable<ApplicationUser> ApplyFilter(IQueryable<ApplicationUser> query, UserFilter filter)
    {
        if (!string.IsNullOrWhiteSpace(filter.GlobalFilter))
        {
            var term = filter.GlobalFilter.Trim();
            query = query.Where(u =>
                (u.FirstName + " " + u.LastName).Contains(term) ||
                u.Email!.Contains(term));
        }

        if (!string.IsNullOrWhiteSpace(filter.Name))
        {
            var name = filter.Name.Trim();
            query = query.Where(u => (u.FirstName + " " + u.LastName).Contains(name));
        }

        if (!string.IsNullOrWhiteSpace(filter.Email))
        {
            var email = filter.Email.Trim();
            query = query.Where(u => u.Email!.Contains(email));
        }

        if (filter.Role is { } role)
        {
            query = query.Where(u => u.Role == role);
        }

        return query;
    }
}
