using Casino.Application.Users;
using Casino.Domain.Enums;
using Casino.Domain.Models;
using Casino.Web.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Casino.Web.Controllers;

[ApiController]
[Authorize(Roles = nameof(UserRole.Admin))]
public class UsersController : ControllerBase
{
    private readonly IGetUsersPageUseCase _getUsersPageUseCase;
    private readonly ICreateUserUseCase _createUserUseCase;
    private readonly IUpdateUserUseCase _updateUserUseCase;
    private readonly IDeleteUserUseCase _deleteUserUseCase;

    public UsersController(
        IGetUsersPageUseCase getUsersPageUseCase,
        ICreateUserUseCase createUserUseCase,
        IUpdateUserUseCase updateUserUseCase,
        IDeleteUserUseCase deleteUserUseCase)
    {
        _getUsersPageUseCase = getUsersPageUseCase;
        _createUserUseCase = createUserUseCase;
        _updateUserUseCase = updateUserUseCase;
        _deleteUserUseCase = deleteUserUseCase;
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

    // POST /users  body: { firstName, lastName, email, password, dateOfBirth, role }  (role: Customer | Bookmaker | Admin)
    // 201 + nový uživatel | 400 validace (obsazený e-mail, slabé heslo, nezletilý…)
    [HttpPost("/users")]
    [ValidateAntiForgeryToken]
    public async Task<ActionResult<UserListItem>> Create(CreateUserRequest request, CancellationToken cancellationToken)
    {
        var create = new UserCreate(
            request.FirstName, request.LastName, request.Email, request.Password,
            request.DateOfBirth!.Value, request.Role!.Value);
        var result = await _createUserUseCase.CreateAsync(create, cancellationToken);

        return result.Succeeded
            ? StatusCode(StatusCodes.Status201Created, result.User)
            : ToErrorResponse(result);
    }

    // PUT /users/{id}  body: { firstName, lastName, email, isBlocked, password? }
    // 200 + upravený uživatel | 400 validace | 403 admin účet | 404 neexistuje
    [HttpPut("/users/{id}")]
    [ValidateAntiForgeryToken] // token posílá request.js v hlavičce X-CSRF-TOKEN
    public async Task<ActionResult<UserListItem>> Update(string id, UpdateUserRequest request, CancellationToken cancellationToken)
    {
        var update = new UserUpdate(request.FirstName, request.LastName, request.Email, request.IsBlocked, request.Password);
        var result = await _updateUserUseCase.UpdateAsync(id, update, cancellationToken);

        return result.Succeeded ? result.User! : ToErrorResponse(result);
    }

    // DELETE /users/{id}
    // 204 | 403 admin účet | 404 neexistuje | 409 má tikety / události
    [HttpDelete("/users/{id}")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(string id, CancellationToken cancellationToken)
    {
        var result = await _deleteUserUseCase.DeleteAsync(id, cancellationToken);

        return result.Succeeded ? NoContent() : ToErrorResponse(result);
    }

    // Chyby jako ProblemDetails – request.js z nich vezme text pro uživatele (detail, resp. errors).
    private ActionResult ToErrorResponse(UserOperationResult result)
    {
        var message = string.Join(" ", result.Errors);

        switch (result.Status)
        {
            case UserOperationStatus.NotFound:
                return Problem(detail: message, statusCode: StatusCodes.Status404NotFound);
            case UserOperationStatus.Forbidden:
                return Problem(detail: message, statusCode: StatusCodes.Status403Forbidden);
            case UserOperationStatus.Conflict:
                return Problem(detail: message, statusCode: StatusCodes.Status409Conflict);
            default:
                foreach (var error in result.Errors)
                {
                    ModelState.AddModelError(string.Empty, error);
                }

                return ValidationProblem(ModelState);
        }
    }
}
