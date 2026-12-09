using System.Globalization;
using System.Text;
using Casino.Domain.Entities;
using Casino.Domain.Enums;
using Casino.Infrastructure.Identity;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace Casino.Infrastructure.Data;

// Vzoroví uživatelé pro vývoj (spouští se jen v Development prostředí, viz Program.cs).
// Všichni mají heslo "1234" a e-mail ve tvaru jmeno.prijmeniN@sample.casino.cz.
internal static class SampleUserSeeder
{
    private const string EmailDomain = "sample.casino.cz";
    private const string Password = "1234";
    private const int BookmakerCount = 15;
    private const int CustomerCount = 82;

    private static readonly string[] MaleFirstNames =
    [
        "Jan", "Petr", "Josef", "Pavel", "Martin", "Tomáš", "Jaroslav", "Miroslav", "Zdeněk", "Václav",
        "Michal", "František", "Jiří", "Lukáš", "Jakub", "David", "Ondřej", "Vojtěch", "Filip", "Marek"
    ];

    private static readonly string[] FemaleFirstNames =
    [
        "Jana", "Marie", "Eva", "Hana", "Anna", "Lenka", "Kateřina", "Lucie", "Věra", "Alena",
        "Petra", "Veronika", "Martina", "Tereza", "Michaela", "Jitka", "Barbora", "Klára", "Zuzana", "Eliška"
    ];

    private static readonly (string Male, string Female)[] LastNames =
    [
        ("Novák", "Nováková"), ("Svoboda", "Svobodová"), ("Novotný", "Novotná"), ("Dvořák", "Dvořáková"),
        ("Černý", "Černá"), ("Procházka", "Procházková"), ("Kučera", "Kučerová"), ("Veselý", "Veselá"),
        ("Horák", "Horáková"), ("Němec", "Němcová"), ("Marek", "Marková"), ("Pospíšil", "Pospíšilová"),
        ("Pokorný", "Pokorná"), ("Hájek", "Hájková"), ("Král", "Králová"), ("Jelínek", "Jelínková"),
        ("Růžička", "Růžičková"), ("Beneš", "Benešová"), ("Fiala", "Fialová"), ("Sedláček", "Sedláčková")
    ];

    public static async Task SeedAsync(CasinoDbContext context, UserManager<ApplicationUser> userManager)
    {
        if (await userManager.Users.AnyAsync(u => u.Email!.EndsWith("@" + EmailDomain)))
        {
            return;
        }

        // Pevný seed → při každém novém naplnění databáze vzniknou stejní uživatelé.
        var random = new Random(42);

        // Heslo se hashuje jen jednou a hash se použije pro všechny (hashování je záměrně pomalé).
        var passwordHash = userManager.PasswordHasher.HashPassword(new ApplicationUser(), Password);

        await using var transaction = await context.Database.BeginTransactionAsync();

        for (var i = 1; i <= BookmakerCount + CustomerCount; i++)
        {
            var role = i <= BookmakerCount ? UserRole.Bookmaker : UserRole.Customer;
            var isFemale = random.Next(2) == 0;
            var firstName = isFemale
                ? FemaleFirstNames[random.Next(FemaleFirstNames.Length)]
                : MaleFirstNames[random.Next(MaleFirstNames.Length)];
            var (maleLastName, femaleLastName) = LastNames[random.Next(LastNames.Length)];
            var lastName = isFemale ? femaleLastName : maleLastName;
            var email = $"{ToAscii(firstName)}.{ToAscii(lastName)}{i}@{EmailDomain}";

            var user = new ApplicationUser
            {
                UserName = email,
                Email = email,
                EmailConfirmed = true,
                FirstName = firstName,
                LastName = lastName,
                DateOfBirth = new DateTime(1960, 1, 1).AddDays(random.Next(365 * 43)), // 1960–2002, vždy plnoletí
                Role = role,
                IsBlocked = role == UserRole.Customer && random.Next(10) == 0, // cca každý 10. zákazník
                PasswordHash = passwordHash
            };

            var result = await userManager.CreateAsync(user);
            if (!result.Succeeded)
            {
                throw new InvalidOperationException(
                    $"Seeding sample user '{email}' failed: {string.Join(", ", result.Errors.Select(e => e.Description))}");
            }

            // Stejně jako při registraci má každý uživatel peněženku.
            var balance = role == UserRole.Customer ? Math.Round((decimal)(random.NextDouble() * 5000), 2) : 0m;
            context.Wallets.Add(new Wallet { UserId = user.Id, Balance = balance });
        }

        await context.SaveChangesAsync();
        await transaction.CommitAsync();
    }

    // "Kateřina" → "katerina"
    private static string ToAscii(string text)
    {
        var builder = new StringBuilder();
        foreach (var c in text.Normalize(NormalizationForm.FormD))
        {
            if (CharUnicodeInfo.GetUnicodeCategory(c) != UnicodeCategory.NonSpacingMark)
            {
                builder.Append(char.ToLowerInvariant(c));
            }
        }

        return builder.ToString();
    }
}
