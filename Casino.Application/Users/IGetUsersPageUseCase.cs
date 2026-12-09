using Casino.Domain.Models;

namespace Casino.Application.Users;

public interface IGetUsersPageUseCase
{
    // pageNumber se počítá od 1. Stránka mimo rozsah vrací prázdné Items s vyplněným TotalPages.
    Task<PagedResult<UserListItem>> GetPageAsync(UserFilter filter, int pageSize, int pageNumber, CancellationToken cancellationToken = default);
}
