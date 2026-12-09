using Casino.Application.Common;
using Casino.Domain.Enums;
using Casino.Domain.Interfaces;
using Casino.Domain.Models;

namespace Casino.Application.Users;

// Založení zákazníka, bookmakera nebo admina adminem (včetně prázdné peněženky – řeší registrar).
public class CreateUserUseCase : ICreateUserUseCase
{
    private readonly IUserRegistrar _registrar;

    public CreateUserUseCase(IUserRegistrar registrar)
    {
        _registrar = registrar;
    }

    public async Task<UserOperationResult> CreateAsync(UserCreate create, CancellationToken cancellationToken = default)
    {
        if (!Enum.IsDefined(create.Role))
        {
            return UserOperationResult.Invalid("Neplatná role.");
        }

        var firstName = create.FirstName.Trim();
        var lastName = create.LastName.Trim();
        var email = create.Email.Trim();

        var errors = new List<string>();
        if (firstName.Length == 0) errors.Add("Zadejte jméno.");
        if (lastName.Length == 0) errors.Add("Zadejte příjmení.");
        if (email.Length == 0) errors.Add("Zadejte e-mail.");
        if (string.IsNullOrEmpty(create.Password)) errors.Add("Zadejte heslo.");
        if (!AgePolicy.IsAdult(create.DateOfBirth, DateTime.Today))
        {
            errors.Add($"Uživatel musí mít alespoň {AgePolicy.MinimumAge} let.");
        }

        if (errors.Count > 0)
        {
            return UserOperationResult.Invalid(errors);
        }

        var result = await _registrar.CreateUserAsync(
            email, create.Password, firstName, lastName, create.DateOfBirth, create.Role, cancellationToken);

        if (!result.Succeeded)
        {
            return UserOperationResult.Invalid(result.Errors); // např. obsazený e-mail
        }

        var user = result.User!;
        return UserOperationResult.Success(
            new UserListItem(user.Id, user.FirstName, user.LastName, user.Email, user.Role, user.IsBlocked));
    }
}
