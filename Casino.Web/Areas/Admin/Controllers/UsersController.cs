using Casino.Application.Users;
using Casino.Domain.Enums;
using Casino.Domain.Models;
using Casino.Web.Areas.Admin.Models;
using Casino.Web.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using Microsoft.AspNetCore.Routing;

namespace Casino.Web.Areas.Admin.Controllers;

// Area „Admin“ – správa uživatelů. Klasické MVC: každá akce vrací hotové HTML (View) nebo přesměrování,
// prohlížeč nepotřebuje žádný JavaScript.
//
// Stav stránky je v query stringu, takže odkaz jde sdílet a F5 nic neztratí:
//   GET  /admin/users?globalFilter=&name=&email=&role=&pageSize=&pageNumber=   – tabulka s filtry
//              &selected={id}                                            – + detail uživatele v panelu
//              &mode=Edit | &mode=Create                                 – + formulář úprav / nového uživatele
//              &confirmDelete=true                                       – + potvrzení smazání
//   POST /admin/users/create        – nový uživatel
//   POST /admin/users/{id}/edit     – úprava uživatele
//   POST /admin/users/{id}/delete   – smazání uživatele
//
// POST formuláře mají filtry tabulky v query stringu své action URL. Po úspěchu se přesměruje zpět
// na stejnou stránku tabulky (Post/Redirect/Get) s hláškou v TempData. Při chybě validace se stránka
// vykreslí znovu s vyplněným formulářem a chybami u polí.
[Area("Admin")]
[Authorize(Roles = nameof(UserRole.Admin))]
[Route("admin/users")]
public class UsersController : Controller
{
    // Areas/Admin/Views/Users/Index.cshtml – vrací ho i POST akce při chybě validace.
    private const string AdminView = nameof(Index);

    private readonly IGetUsersPageUseCase _getUsersPageUseCase;
    private readonly IGetUserUseCase _getUserUseCase;
    private readonly ICreateUserUseCase _createUserUseCase;
    private readonly IUpdateUserUseCase _updateUserUseCase;
    private readonly IDeleteUserUseCase _deleteUserUseCase;

    public UsersController(
        IGetUsersPageUseCase getUsersPageUseCase,
        IGetUserUseCase getUserUseCase,
        ICreateUserUseCase createUserUseCase,
        IUpdateUserUseCase updateUserUseCase,
        IDeleteUserUseCase deleteUserUseCase)
    {
        _getUsersPageUseCase = getUsersPageUseCase;
        _getUserUseCase = getUserUseCase;
        _createUserUseCase = createUserUseCase;
        _updateUserUseCase = updateUserUseCase;
        _deleteUserUseCase = deleteUserUseCase;
    }

    [HttpGet("")]
    public async Task<IActionResult> Index(
        [FromQuery] UserListQuery query,
        [FromQuery] string? selected,
        [FromQuery] UserPanelMode? mode,
        [FromQuery] bool confirmDelete,
        CancellationToken cancellationToken)
    {
        query.Normalize();

        if (mode == UserPanelMode.Create)
        {
            return View(AdminView, await BuildModelAsync(query, UserPanelMode.Create, null, cancellationToken));
        }

        if (string.IsNullOrEmpty(selected))
        {
            return View(AdminView, await BuildModelAsync(query, UserPanelMode.None, null, cancellationToken));
        }

        var user = await _getUserUseCase.GetAsync(selected, cancellationToken);
        if (user is null)
        {
            TempData[FlashMessage.Error] = "Uživatel nebyl nalezen.";
            return RedirectToIndex(query);
        }

        // Admin účty nejde upravovat ani mazat – i s ?mode=Edit v URL se ukáže jen detail.
        var panelMode = mode == UserPanelMode.Edit && user.Role != UserRole.Admin ? UserPanelMode.Edit : UserPanelMode.View;
        var model = await BuildModelAsync(query, panelMode, user, cancellationToken);
        if (panelMode == UserPanelMode.Edit)
        {
            model.EditForm = EditUserForm.From(user);
            model.ConfirmDelete = confirmDelete;
        }

        return View(AdminView, model);
    }

    [HttpPost("create")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(
        [FromQuery] UserListQuery query,
        [Bind(Prefix = nameof(UserAdminViewModel.CreateForm))] CreateUserForm form,
        CancellationToken cancellationToken)
    {
        query.Normalize();

        if (IsFormValid(nameof(UserAdminViewModel.CreateForm)))
        {
            var create = new UserCreate(
                form.FirstName, form.LastName, form.Email, form.Password,
                form.DateOfBirth!.Value, form.Role!.Value);
            var result = await _createUserUseCase.CreateAsync(create, cancellationToken);

            if (result.Succeeded)
            {
                TempData[FlashMessage.Success] = $"Uživatel {result.User!.FirstName} {result.User.LastName} byl vytvořen.";
                return RedirectToIndex(query, result.User.Id);
            }

            AddErrors(result); // např. obsazený e-mail, slabé heslo, nezletilý
        }

        var model = await BuildModelAsync(query, UserPanelMode.Create, null, cancellationToken);
        model.CreateForm = form;
        return View(AdminView, model);
    }

    [HttpPost("{id}/edit")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(
        string id,
        [FromQuery] UserListQuery query,
        [Bind(Prefix = nameof(UserAdminViewModel.EditForm))] EditUserForm form,
        CancellationToken cancellationToken)
    {
        query.Normalize();

        if (IsFormValid(nameof(UserAdminViewModel.EditForm)))
        {
            var update = new UserUpdate(form.FirstName, form.LastName, form.Email, form.IsBlocked);
            var result = await _updateUserUseCase.UpdateAsync(id, update, cancellationToken);

            if (result.Succeeded)
            {
                TempData[FlashMessage.Success] = $"Uživatel {result.User!.FirstName} {result.User.LastName} byl uložen.";
                return RedirectToIndex(query, id);
            }

            if (result.Status != UserOperationStatus.Invalid)
            {
                // Neexistuje / admin účet – formulář nemá smysl ukazovat znovu.
                TempData[FlashMessage.Error] = $"Uživatele se nepodařilo uložit. {string.Join(" ", result.Errors)}";
                return RedirectToIndex(query, result.Status == UserOperationStatus.NotFound ? null : id);
            }

            AddErrors(result);
        }

        var user = await _getUserUseCase.GetAsync(id, cancellationToken);
        if (user is null)
        {
            TempData[FlashMessage.Error] = "Uživatel nebyl nalezen.";
            return RedirectToIndex(query);
        }

        var model = await BuildModelAsync(query, UserPanelMode.Edit, user, cancellationToken);
        model.EditForm = form;
        return View(AdminView, model);
    }

    [HttpPost("{id}/delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(string id, [FromQuery] UserListQuery query, CancellationToken cancellationToken)
    {
        query.Normalize();

        var user = await _getUserUseCase.GetAsync(id, cancellationToken); // jen kvůli jménu v hlášce
        var result = await _deleteUserUseCase.DeleteAsync(id, cancellationToken);

        if (result.Succeeded)
        {
            TempData[FlashMessage.Success] = user is null
                ? "Uživatel byl smazán."
                : $"Uživatel {user.FirstName} {user.LastName} byl smazán.";
            return RedirectToIndex(query);
        }

        // 403 admin účet, 409 má tikety / události, 404 neexistuje
        TempData[FlashMessage.Error] = $"Uživatele se nepodařilo smazat. {string.Join(" ", result.Errors)}";
        return RedirectToIndex(query, result.Status == UserOperationStatus.NotFound ? null : id);
    }

    // ---------- Pomocné ----------

    private async Task<UserAdminViewModel> BuildModelAsync(
        UserListQuery query, UserPanelMode mode, UserListItem? selected, CancellationToken cancellationToken)
    {
        var users = await _getUsersPageUseCase.GetPageAsync(query.ToFilter(), query.PageSize, query.PageNumber, cancellationToken);

        // Stránka mimo rozsah (např. stará URL nebo smazání posledního záznamu na stránce) → poslední stránka.
        if (users.Items.Count == 0 && users.TotalPages > 0 && query.PageNumber > users.TotalPages)
        {
            query.PageNumber = users.TotalPages;
            users = await _getUsersPageUseCase.GetPageAsync(query.ToFilter(), query.PageSize, query.PageNumber, cancellationToken);
        }

        return new UserAdminViewModel { Query = query, Users = users, Mode = mode, Selected = selected };
    }

    private RedirectToActionResult RedirectToIndex(UserListQuery query, string? selected = null)
    {
        var values = query.ToRouteValues();
        if (selected is not null) values["selected"] = selected;
        return RedirectToAction(nameof(Index), new RouteValueDictionary(values!));
    }

    // Kontroluje jen pole daného formuláře – případné chyby z query stringu (filtry) se ignorují.
    private bool IsFormValid(string prefix) =>
        ModelState.FindKeysWithPrefix(prefix).All(entry => entry.Value.ValidationState != ModelValidationState.Invalid);

    // Chyby z use case (Identity, věk…) nepatří ke konkrétnímu poli → souhrn nad formulářem.
    private void AddErrors(UserOperationResult result)
    {
        foreach (var error in result.Errors)
        {
            ModelState.AddModelError(string.Empty, error);
        }
    }
}
