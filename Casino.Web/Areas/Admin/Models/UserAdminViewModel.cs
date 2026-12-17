using Casino.Application.Common;
using Casino.Domain.Enums;
using Casino.Domain.Models;

namespace Casino.Web.Areas.Admin.Models;

// Co je v bočním panelu vedle tabulky.
public enum UserPanelMode
{
    None,   // panel zavřený
    View,   // detail vybraného uživatele
    Edit,   // formulář úprav vybraného uživatele
    Create  // formulář nového uživatele
}

// Model admin dashboardu (Areas/Admin/Views/Users/Index.cshtml): tabulka uživatelů + boční panel.
public class UserAdminViewModel
{
    public required UserListQuery Query { get; init; }
    public required PagedResult<UserListItem> Users { get; init; }

    public UserPanelMode Mode { get; init; }
    public UserListItem? Selected { get; init; }
    public bool ConfirmDelete { get; set; }

    public CreateUserForm CreateForm { get; set; } = new();
    public EditUserForm EditForm { get; set; } = new();

    // Atribut max u data narození (kalendář v prohlížeči nenabídne mladší datum).
    public static string LatestAdultBirthDate => DateTime.Today.AddYears(-AgePolicy.MinimumAge).ToString("yyyy-MM-dd");

    // Odkaz na admin stránku: aktuální filtry + to, co je v něm předané (výběr, režim panelu, stránka).
    public Dictionary<string, string> RouteValues(
        string? selected = null, UserPanelMode mode = UserPanelMode.None, bool confirmDelete = false, int? pageNumber = null)
    {
        var values = Query.ToRouteValues(pageNumber);
        if (selected is not null) values["selected"] = selected;
        if (mode is UserPanelMode.Edit or UserPanelMode.Create) values["mode"] = mode.ToString();
        if (confirmDelete) values["confirmDelete"] = "true";
        return values;
    }

    // Action URL POST formuláře: /admin/users/{id}/edit?filtry… (id musí být ve slovníku – asp-all-route-data
    // přepíše hodnoty z asp-route-*, takže je nejde kombinovat).
    public Dictionary<string, string> FormRouteValues(string? id = null)
    {
        var values = Query.ToRouteValues();
        if (id is not null) values["id"] = id;
        return values;
    }

    public static string RoleBadge(UserRole role) => role switch
    {
        UserRole.Admin => "text-bg-danger",
        UserRole.Bookmaker => "text-bg-warning",
        _ => "text-bg-secondary"
    };
}
