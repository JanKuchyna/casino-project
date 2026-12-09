using Casino.Domain.Interfaces;
using Casino.Domain.Models;

namespace Casino.Application.Users;

public class GetUsersPageUseCase : IGetUsersPageUseCase
{
    public const int MaxPageSize = 100;

    private readonly IUserReader _userReader;

    public GetUsersPageUseCase(IUserReader userReader)
    {
        _userReader = userReader;
    }

    public async Task<PagedResult<UserListItem>> GetPageAsync(UserFilter filter, int pageSize, int pageNumber, CancellationToken cancellationToken = default)
    {
        if (pageSize is < 1 or > MaxPageSize)
        {
            throw new ArgumentOutOfRangeException(nameof(pageSize), pageSize, $"Velikost stránky musí být 1–{MaxPageSize}.");
        }

        if (pageNumber < 1)
        {
            throw new ArgumentOutOfRangeException(nameof(pageNumber), pageNumber, "Číslo stránky musí být alespoň 1.");
        }

        var totalCount = await _userReader.CountAsync(filter, cancellationToken);
        var totalPages = (int)Math.Ceiling(totalCount / (double)pageSize);

        // Stránka mimo rozsah: nedotazujeme se na data, vracíme prázdný seznam s počtem stránek.
        if (pageNumber > totalPages)
        {
            return new PagedResult<UserListItem>([], pageNumber, pageSize, totalCount, totalPages);
        }

        var items = await _userReader.GetAsync(filter, (pageNumber - 1) * pageSize, pageSize, cancellationToken);
        return new PagedResult<UserListItem>(items, pageNumber, pageSize, totalCount, totalPages);
    }
}
