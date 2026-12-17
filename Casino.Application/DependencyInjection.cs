using Casino.Application.Auth;
using Casino.Application.CasinoGames;
using Casino.Application.SportEvents;
using Casino.Application.Tickets;
using Casino.Application.Users;
using Casino.Application.Wallet;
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
        services.AddScoped<IGetUserUseCase, GetUserUseCase>();
        services.AddScoped<ICreateUserUseCase, CreateUserUseCase>();
        services.AddScoped<IUpdateUserUseCase, UpdateUserUseCase>();
        services.AddScoped<IDeleteUserUseCase, DeleteUserUseCase>();

        services.AddScoped<IGetWalletUseCase, GetWalletUseCase>();
        services.AddScoped<IDepositFundsUseCase, DepositFundsUseCase>();
        services.AddScoped<IWithdrawFundsUseCase, WithdrawFundsUseCase>();

        services.AddScoped<IGetCasinoGamesUseCase, GetCasinoGamesUseCase>();
        services.AddScoped<IPlayCasinoGameUseCase, PlayCasinoGameUseCase>();

        services.AddScoped<IGetSportEventsUseCase, GetSportEventsUseCase>();
        services.AddScoped<ICreateSportEventUseCase, CreateSportEventUseCase>();
        services.AddScoped<IToggleSportEventActiveUseCase, ToggleSportEventActiveUseCase>();
        services.AddScoped<IDeleteSportEventUseCase, DeleteSportEventUseCase>();
        services.AddScoped<ISetOddUseCase, SetOddUseCase>();
        services.AddScoped<ISettleSportEventUseCase, SettleSportEventUseCase>();

        services.AddScoped<IPlaceTicketUseCase, PlaceTicketUseCase>();
        services.AddScoped<IGetTicketsUseCase, GetTicketsUseCase>();

        return services;
    }
}