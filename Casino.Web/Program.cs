using Casino.Application;
using Casino.Infrastructure;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Localization;
using Microsoft.AspNetCore.Mvc.Authorization;
using Casino.Infrastructure.Data;
using Casino.Web.Filters;
using System.Globalization;
using System.Text.Json.Serialization;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddApplication();
builder.Services.AddInfrastructure(builder.Configuration);

builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(options =>
    {
        options.LoginPath = "/login";
        options.LogoutPath = "/logout";
        options.AccessDeniedPath = "/login";
    });
// Každá akce controlleru vyžaduje přihlášení, pokud nemá [AllowAnonymous].
// Nepřihlášený uživatel je přesměrován na LoginPath (/login).
builder.Services.AddControllersWithViews(options =>
{
    options.Filters.Add(new AuthorizeFilter());
    // Zablokovaný (nebo smazaný) uživatel nesmí volat žádnou akci, i když má platnou cookie.
    options.Filters.Add<BlockedUserFilter>();
})
    // Enumy (např. role) v JSON odpovědích jako text ("Admin"), ne jako číslo.
    .AddJsonOptions(options => options.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter()));

// Antiforgery token pro fetch požadavky (PUT/DELETE z JS) se posílá v hlavičce –
// hodnotu dává _Layout do <meta name="csrf-token">, odesílá ji wwwroot/js/shared/request.js.
builder.Services.AddAntiforgery(options => options.HeaderName = "X-CSRF-TOKEN");

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    // Vzoroví uživatelé (bookmakeři, zákazníci) jen pro vývoj.
    await DbSeeder.SeedAsync(scope.ServiceProvider, includeSampleUsers: app.Environment.IsDevelopment());
}

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();

// Desetinná tečka (1.85) z <input type="number"> se bude parsovat správně i na českých Windows.
var defaultCulture = CultureInfo.InvariantCulture;
app.UseRequestLocalization(new RequestLocalizationOptions
{
    DefaultRequestCulture = new RequestCulture(defaultCulture),
    SupportedCultures = new List<CultureInfo> { defaultCulture },
    SupportedUICultures = new List<CultureInfo> { defaultCulture }
});

app.UseRouting();

app.UseAuthentication();
app.UseAuthorization();

app.MapStaticAssets();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}")
    .WithStaticAssets();

app.Run();