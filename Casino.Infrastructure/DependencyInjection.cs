using Casino.Domain.Interfaces;
using Casino.Infrastructure.Data;
using Casino.Infrastructure.Identity;
using Casino.Infrastructure.Repositories;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Casino.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        var connectionString = configuration.GetConnectionString("DefaultConnection")
            ?? throw new InvalidOperationException("Connection string 'DefaultConnection' not found.");

        services.AddDbContext<CasinoDbContext>(options => options.UseSqlServer(connectionString));

        services.AddIdentityCore<ApplicationUser>(options =>
            {
                options.Password.RequiredLength = 4;
                options.Password.RequireUppercase = false;
                options.Password.RequireLowercase = false;
                options.Password.RequireNonAlphanumeric = false;
                options.User.RequireUniqueEmail = true;
            })
            .AddEntityFrameworkStores<CasinoDbContext>();

        services.AddScoped<IUserAuthenticator, UserAuthenticator>();
        services.AddScoped<IUserRegistrar, UserRegistrar>();
        services.AddScoped<IUserReader, UserReader>();
        services.AddScoped<IUserEditor, UserEditor>();

        services.AddScoped<IUnitOfWork>(sp => sp.GetRequiredService<CasinoDbContext>());
        services.AddScoped(typeof(IRepository<>), typeof(Repository<>));
        services.AddScoped<ISportEventRepository, SportEventRepository>();
        services.AddScoped<IOddRepository, OddRepository>();
        services.AddScoped<ITicketRepository, TicketRepository>();
        services.AddScoped<IWalletRepository, WalletRepository>();
        services.AddScoped<IWalletTransactionRepository, WalletTransactionRepository>();
        services.AddScoped<ICasinoGameRepository, CasinoGameRepository>();

        return services;
    }
}
