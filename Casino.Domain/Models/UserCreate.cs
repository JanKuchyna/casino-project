using Casino.Domain.Enums;

namespace Casino.Domain.Models;

// Nový uživatel zakládaný adminem (Customer, Bookmaker nebo Admin).
public record UserCreate(
    string FirstName,
    string LastName,
    string Email,
    string Password,
    DateTime DateOfBirth,
    UserRole Role);
