using Casino.Application.Common;
using Casino.Domain.Enums;
using Casino.Domain.Interfaces;

namespace Casino.Application.Auth;

public class RegisterUseCase : IRegisterUseCase
{
    private readonly IUserRegistrar _registrar;

    public RegisterUseCase(IUserRegistrar registrar)
    {
        _registrar = registrar;
    }

    // Veřejná registrace vytváří vždy jen zákaznický účet.
    // Bookmakery a další adminy zakládá admin z admin panelu.
    public async Task<RegisterResult> RegisterCustomerAsync(
        string email,
        string password,
        string firstName,
        string lastName,
        DateTime dateOfBirth,
        CancellationToken cancellationToken = default)
    {
        if (!AgePolicy.IsAdult(dateOfBirth, DateTime.Today))
        {
            return RegisterResult.Failure($"Registrace je povolena až od {AgePolicy.MinimumAge} let.");
        }

        var result = await _registrar.CreateUserAsync(
            email, password, firstName, lastName, dateOfBirth, UserRole.Customer, cancellationToken);

        return result.Succeeded
            ? RegisterResult.Success(result.User!)
            : RegisterResult.Failure(result.Errors);
    }
}
