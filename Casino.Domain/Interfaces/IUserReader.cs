using Casino.Domain.Models;

namespace Casino.Domain.Interfaces;

// Čtení seznamu uživatelů (implementace nad ASP.NET Identity v Infrastructure).
public interface IUserReader
{
    Task<UserListItem?> FindByIdAsync(string id, CancellationToken cancellationToken = default);

    Task<int> CountAsync(UserFilter filter, CancellationToken cancellationToken = default);

    // Vrací uživatele seřazené podle příjmení a jména, přeskočí 'skip' záznamů a vezme nejvýše 'take'.
    Task<IReadOnlyList<UserListItem>> GetAsync(UserFilter filter, int skip, int take, CancellationToken cancellationToken = default);
}
