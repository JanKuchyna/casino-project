using Casino.Domain.Enums;

namespace Casino.Domain.Models;

public record UserListItem(
    string Id,
    string FirstName,
    string LastName,
    string Email,
    UserRole Role,
    bool IsBlocked);
