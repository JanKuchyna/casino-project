using Casino.Domain.Enums;

namespace Casino.Web.Models;

// Jeden řádek tabulky uživatelů v admin panelu (Views/Home/Dashboard/Admin/_UserTable.cshtml).
public record UserTableRowViewModel(string Name, string Email, string Login, UserRole Role);
