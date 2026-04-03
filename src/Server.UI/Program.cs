using Blazored.LocalStorage;
using Blazored.SessionStorage;
using CleanArchitecture.Blazor.Application;
using CleanArchitecture.Blazor.Application.ATXModels;
using CleanArchitecture.Blazor.Application.Common.Interfaces.Identity;
using CleanArchitecture.Blazor.Infrastructure;
using CleanArchitecture.Blazor.Infrastructure.Persistence;
using CleanArchitecture.Blazor.Server.UI;
using CleanArchitecture.Blazor.Server.UI.Services.Repositorio;
using CleanArchitecture.Blazor.Server.UI.Utility;
using Microsoft.AspNetCore.Components.Server.ProtectedBrowserStorage;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore.Metadata.Internal;
using Microsoft.Extensions.Options;
using MudBlazor.Services;
using Toolbelt.Blazor.Extensions.DependencyInjection;

var builder = WebApplication.CreateBuilder(args);

// ===============================
// HOST & LOGGING
// ===============================
builder.RegisterSerilog();
builder.WebHost.UseStaticWebAssets();

// ===============================
// CLEAN ARCHITECTURE
// ===============================
builder.Services
    .AddApplication()
    .AddInfrastructure(builder.Configuration)
    .AddServerUI(builder.Configuration);

builder.Services.Configure<IdentitySettings>(
    builder.Configuration.GetSection("IdentitySettings"));

builder.Services.AddSingleton<IIdentitySettings>(sp =>
    sp.GetRequiredService<IOptions<IdentitySettings>>().Value);



builder.Services.AddScoped(sp =>
{
    var navigationManager = sp.GetRequiredService<NavigationManager>();

    return new HttpClient
    {
        BaseAddress = new Uri(navigationManager.BaseUri)
    };
});


// ===============================
// UI / MUD BLAZOR
// ===============================
builder.Services.AddMudServices(options =>
{
    options.PopoverOptions.ThrowOnDuplicateProvider = false;
});

builder.Services.AddHotKeys2();
builder.Services.AddTransient<MudLocalizer, CustomMudLocalizerImpl>();
builder.Services.AddScoped<IRepositorio, Repositorio>();

// ===============================
// HTTP → API
// ===============================
builder.Services.AddHttpClient("Api", client =>
{
    client.BaseAddress = new Uri(builder.Configuration["Api:BaseUrl"]!);
});

// ===============================
// STORAGE
// ===============================
builder.Services.AddScoped<ProtectedLocalStorage>();
builder.Services.AddScoped<ProtectedSessionStorage>();
builder.Services.AddBlazoredSessionStorage();
builder.Services.AddLocalization();

// ===============================
// STATE
// ===============================
builder.Services.AddSingleton<StateContainer>();







builder.Services.AddRazorPages();






// ===============================
// BUILD
// ===============================
var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    var userManager = scope.ServiceProvider.GetRequiredService<UserManager<ApplicationUser>>();

    var user = await userManager.FindByNameAsync("admin");

    if (user == null)
    {
        var newUser = new ApplicationUser
        {
            UserName = "admin",
            Email = "admin@test.com",
            IsActive = true,
            EmailConfirmed = true
        };

        await userManager.CreateAsync(newUser, "Admin123!");
    }
}

// ===============================
// PIPELINE (delegado al extension method)
// ===============================
app.ConfigureServer(builder.Configuration);

// ===============================
// DATABASE INIT
// ===============================
await app.InitializeDatabaseAsync();

// ===============================
// RUN
// ===============================
await app.RunAsync();