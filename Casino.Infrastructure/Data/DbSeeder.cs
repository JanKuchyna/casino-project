using Casino.Domain.Entities;
using Casino.Domain.Enums;
using Casino.Infrastructure.Identity;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace Casino.Infrastructure.Data;

public static class DbSeeder
{
    public static async Task SeedAsync(IServiceProvider services, bool includeSampleUsers = false)
    {
        var context = services.GetRequiredService<CasinoDbContext>();
        await context.Database.MigrateAsync();

        var userManager = services.GetRequiredService<UserManager<ApplicationUser>>();

        await CreateUserAsync(userManager, "admin@casino.cz", "1234", "Adam", "Administrátor", new DateTime(1985, 1, 1), UserRole.Admin);
        await CreateUserAsync(userManager, "bookmaker@casino.cz", "1234", "Božena", "Sázková", new DateTime(1990, 5, 15), UserRole.Bookmaker);
        await CreateUserAsync(userManager, "customer@casino.cz", "1234", "Karel", "Zákazník", new DateTime(1995, 9, 30), UserRole.Customer);

        await SeedCasinoGamesAsync(context);

        if (includeSampleUsers)
        {
            await SampleUserSeeder.SeedAsync(context, userManager);
        }
    }

    private static async Task SeedCasinoGamesAsync(CasinoDbContext context)
    {
        if (await context.CasinoGames.AnyAsync())
        {
            return;
        }

        context.CasinoGames.AddRange(
            new CasinoGame
            {
                Name = "Hod mincí (Panna / Orel)",
                Description = "Klasický hod mincí s vysokou šancí na výhru a rychlou výplatou.",
                WinRate = 48.0m
            },
            new CasinoGame
            {
                Name = "Evropská ruleta (Červená / Černá)",
                Description = "Sázka na barvu v evropské ruletě s jednou nulou.",
                WinRate = 47.0m
            },
            new CasinoGame
            {
                Name = "Zlatý automat 777",
                Description = "Tříválcový výherní automat s nižší pravděpodobností, ale vysokým násobkem výhry.",
                WinRate = 25.0m
            });

        await context.SaveChangesAsync();
    }

    private static async Task CreateUserAsync(
        UserManager<ApplicationUser> userManager,
        string email,
        string password,
        string firstName,
        string lastName,
        DateTime dateOfBirth,
        UserRole role)
    {
        if (await userManager.FindByEmailAsync(email) is not null)
        {
            return;
        }

        var user = new ApplicationUser
        {
            UserName = email,
            Email = email,
            EmailConfirmed = true,
            FirstName = firstName,
            LastName = lastName,
            DateOfBirth = dateOfBirth,
            Role = role
        };

        var result = await userManager.CreateAsync(user, password);
        if (!result.Succeeded)
        {
            throw new InvalidOperationException(
                $"Seeding user '{email}' failed: {string.Join(", ", result.Errors.Select(e => e.Description))}");
        }
    }
}