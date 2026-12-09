using Casino.Application.Auth;
using Casino.Application.Users;
using Microsoft.Extensions.DependencyInjection;

namespace Casino.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        services.AddScoped<ILoginUseCase, LoginUseCase>();
        services.AddScoped<IRegisterUseCase, RegisterUseCase>();
        services.AddScoped<ICheckUserAccessUseCase, CheckUserAccessUseCase>();
        services.AddScoped<IGetUsersPageUseCase, GetUsersPageUseCase>();
        services.AddScoped<ICreateUserUseCase, CreateUserUseCase>();
        services.AddScoped<IUpdateUserUseCase, UpdateUserUseCase>();
        services.AddScoped<IDeleteUserUseCase, DeleteUserUseCase>();

        return services;
    }
}
