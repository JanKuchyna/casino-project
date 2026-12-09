using Casino.Domain.Enums;
using Casino.Domain.Models;

namespace Casino.Domain.Interfaces;

public interface IUserRegistrar
{
    // Vytvoří uživatele s danou rolí (Customer, Bookmaker nebo Admin) včetně prázdné peněženky.
    Task<UserCreationResult> CreateUserAsync(
        string email,
        string password,
        string firstName,
        string lastName,
        DateTime dateOfBirth,
        UserRole role,
        CancellationToken cancellationToken = default);
}
