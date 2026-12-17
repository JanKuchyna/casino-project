using Casino.Domain.Enums;
using Casino.Domain.Models;

namespace Casino.Web.Areas.Admin.Models;

// Filtry a stránkování tabulky uživatelů – čtou se z query stringu:
//   /admin/users?globalFilter=novak&name=&email=&role=Customer&pageSize=20&pageNumber=2
// (pozor: parametr se nesmí jmenovat „page“, to je v ASP.NET rezervovaná route hodnota pro Razor Pages)
public class UserListQuery
{
    public static readonly int[] PageSizes = [10, 20, 50, 100];
    public const int DefaultPageSize = 20;

    public string? GlobalFilter { get; set; }
    public string? Name { get; set; }
    public string? Email { get; set; }
    public UserRole? Role { get; set; }
    public int PageSize { get; set; } = DefaultPageSize;
    public int PageNumber { get; set; } = 1;

    // Neplatné hodnoty z URL (ručně upravený odkaz) nahradí výchozími místo chyby.
    public void Normalize()
    {
        GlobalFilter = Clean(GlobalFilter);
        Name = Clean(Name);
        Email = Clean(Email);
        if (Role is not null && !Enum.IsDefined(Role.Value)) Role = null;
        if (!PageSizes.Contains(PageSize)) PageSize = DefaultPageSize;
        if (PageNumber < 1) PageNumber = 1;

        static string? Clean(string? value) => string.IsNullOrWhiteSpace(value) ? null : value.Trim();
    }

    public UserFilter ToFilter() => new(GlobalFilter, Name, Email, Role);

    // Query string pro odkazy / přesměrování (jen vyplněné a nevýchozí hodnoty, ať jsou URL krátké).
    public Dictionary<string, string> ToRouteValues(int? pageNumber = null)
    {
        var values = new Dictionary<string, string>();
        if (GlobalFilter is not null) values["globalFilter"] = GlobalFilter;
        if (Name is not null) values["name"] = Name;
        if (Email is not null) values["email"] = Email;
        if (Role is not null) values["role"] = Role.Value.ToString();
        if (PageSize != DefaultPageSize) values["pageSize"] = PageSize.ToString();

        var page = pageNumber ?? PageNumber;
        if (page != 1) values["pageNumber"] = page.ToString();

        return values;
    }
}
