using Casino.Application.Users;
using Casino.Domain.Enums;
using Casino.Domain.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Casino.Web.Controllers;

[ApiController]
[Authorize(Roles = nameof(UserRole.Admin))]
public class UsersController : ControllerBase
{
    private readonly IGetUsersPageUseCase _getUsersPageUseCase;

    public UsersController(IGetUsersPageUseCase getUsersPageUseCase)
    {
        _getUsersPageUseCase = getUsersPageUseCase;
    }

    // GET /users/page/{pageSize}/{pageNumber}?globalFilter=&name=&email=&role=
    // Příklad: /users/page/20/1?globalFilter=novak&role=Customer
    [HttpGet("/users/page/{pageSize:int}/{pageNumber:int}")]
    public async Task<ActionResult<PagedResult<UserListItem>>> GetPage(
        int pageSize,
        int pageNumber,
        [FromQuery] string? globalFilter,
        [FromQuery] string? name,
        [FromQuery] string? email,
        [FromQuery] UserRole? role,
        CancellationToken cancellationToken)
    {
        if (pageSize is < 1 or > GetUsersPageUseCase.MaxPageSize)
        {
            ModelState.AddModelError(nameof(pageSize), $"Velikost stránky musí být 1–{GetUsersPageUseCase.MaxPageSize}.");
        }

        if (pageNumber < 1)
        {
            ModelState.AddModelError(nameof(pageNumber), "Číslo stránky musí být alespoň 1.");
        }

        if (!ModelState.IsValid)
        {
            return ValidationProblem(ModelState);
        }

        var filter = new UserFilter(globalFilter, name, email, role);
        return await _getUsersPageUseCase.GetPageAsync(filter, pageSize, pageNumber, cancellationToken);
    }
}
