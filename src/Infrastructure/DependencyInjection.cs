using ActualLab.Fusion;
using CleanArchitecture.Blazor.Application.Common.Interfaces;
using CleanArchitecture.Blazor.Application.Common.Interfaces.MediatorWrapper;
using CleanArchitecture.Blazor.Application.Common.Interfaces.Serialization;
using CleanArchitecture.Blazor.Application.Features.Contacts.Commands.Import;
using CleanArchitecture.Blazor.Application.Features.Fusion;
using CleanArchitecture.Blazor.Domain.Identity;
using CleanArchitecture.Blazor.Infrastructure.Configurations;
using CleanArchitecture.Blazor.Infrastructure.Services.Circuits;
using CleanArchitecture.Blazor.Infrastructure.Services.Identity;
using CleanArchitecture.Blazor.Infrastructure.Services.MediatorWrapper;
using CleanArchitecture.Blazor.Infrastructure.Services.PaddleOCR;
using CleanArchitecture.Blazor.Infrastructure.Services.Serialization;
using FluentEmail.MailKitSmtp;
using Microsoft.AspNetCore.Components.Server.Circuits;
using Microsoft.AspNetCore.Connections;
using Microsoft.Extensions.Configuration;

namespace CleanArchitecture.Blazor.Infrastructure;

public static class DependencyInjection
{
    private const string IDENTITY_SETTINGS_KEY = "IdentitySettings";
    private const string APP_CONFIGURATION_SETTINGS_KEY = "AppConfigurationSettings";
    private const string SMTP_CLIENT_OPTIONS_KEY = "SmtpClientOptions";
    private const string SMTP_CLIENT_OPTIONS_DEFAULT_FROM_EMAIL = "SmtpClientOptions:DefaultFromEmail";
    private const string EMAIL_TEMPLATES_PATH = "Resources/EmailTemplates";
    private const string DEFAULT_FROM_EMAIL = "noreply@blazorserver.com";

    public static IServiceCollection AddInfrastructure(this IServiceCollection services,
        IConfiguration configuration)
    {
        services.AddSettings(configuration)
            .AddDatabase(configuration)
            .AddServices()
            .AddMessageServices(configuration);

        services
            .AddAuthenticationService(configuration)
            .AddFusionCacheService()
            .AddSessionInfoService()
            .AddFusionService();

        services.AddSingleton<IUsersStateContainer, UsersStateContainer>();
        services.AddScoped<IScopedMediator, ScopedMediator>();
        return services;
    }

    // ---------------- SETTINGS ----------------
    private static IServiceCollection AddSettings(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        services.Configure<IdentitySettings>(configuration.GetSection(IDENTITY_SETTINGS_KEY))
            .AddSingleton<IIdentitySettings>(sp =>
                sp.GetRequiredService<IOptions<IdentitySettings>>().Value);

        services.Configure<AppConfigurationSettings>(configuration.GetSection(APP_CONFIGURATION_SETTINGS_KEY))
            .AddSingleton<IApplicationSettings>(sp =>
                sp.GetRequiredService<IOptions<AppConfigurationSettings>>().Value);

        return services;
    }

    // ---------------- DATABASE ----------------
    private static IServiceCollection AddDatabase(
      this IServiceCollection services,
      IConfiguration configuration)
    {
        // ---------------- BUSINESS DB (EF) ----------------
        services.AddDbContext<ApplicationDbContext>(options =>
            options.UseSqlServer(
                configuration["DatabaseSettings:DefaultConnection"],
                b => b.MigrationsAssembly("CleanArchitecture.Blazor.Migrators.MSSQL")
            ));

        services.AddScoped<IApplicationDbContext>(sp =>
            sp.GetRequiredService<ApplicationDbContext>());

        // ---------------- IDENTITY DB ----------------
        services.AddDbContext<IdentitySqlLoginDbContext>(options =>
            options.UseSqlServer(
                configuration.GetConnectionString("IdentityDb"),
                b => b.MigrationsAssembly("CleanArchitecture.Blazor.Migrators.MSSQL")
            ));

        services.AddIdentity<ApplicationUser, ApplicationRole>()
            .AddEntityFrameworkStores<IdentitySqlLoginDbContext>()
            .AddDefaultTokenProviders();

        services.AddAuthentication(options =>
        {
            options.DefaultAuthenticateScheme = IdentityConstants.ApplicationScheme;
            options.DefaultChallengeScheme = IdentityConstants.ApplicationScheme;
            options.DefaultSignInScheme = IdentityConstants.ApplicationScheme;
        })
        .AddIdentityCookies();

        services.AddAuthorization();

        services.AddCascadingAuthenticationState();

        // ---------------- OTHER SERVICES ----------------
        services.AddScoped<IExcelService, ExcelService>();
        services.AddScoped<IDbConnectionFactory, SqlConnectionFactory>();
        services.AddScoped<IPicklistService, PicklistService>();
        services.AddScoped<ApplicationDbContextInitializer>();

        return services;
    }


    // ---------------- MAIL ----------------
    private static IServiceCollection AddMessageServices(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        var smtpOptions = new SmtpClientOptions();
        configuration.GetSection(SMTP_CLIENT_OPTIONS_KEY).Bind(smtpOptions);

        services.AddSingleton(smtpOptions);
        services.AddScoped<IMailService, MailService>();

        var fromEmail = configuration.GetValue<string>(SMTP_CLIENT_OPTIONS_DEFAULT_FROM_EMAIL);

        services.AddFluentEmail(fromEmail ?? DEFAULT_FROM_EMAIL)
            .AddRazorRenderer(Path.Combine(
                Directory.GetCurrentDirectory(), EMAIL_TEMPLATES_PATH))
            .AddMailKitSender(smtpOptions);

        return services;
    }

    // ---------------- AUTH ----------------
    private static IServiceCollection AddAuthenticationService(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        services.AddScoped<IIdentityService, IdentityService>();
        return services;
    }

    // ---------------- CACHE / SESSION ----------------
    private static IServiceCollection AddFusionCacheService(
        this IServiceCollection services)
    {
        services.AddMemoryCache();
        services.AddFusionCache();
        return services;
    }

    private static IServiceCollection AddSessionInfoService(
        this IServiceCollection services)
    {
        services.AddScoped<ICurrentUserContext, CurrentUserContext>();
        services.AddScoped<ICurrentUserAccessor, CurrentUserAccessor>();
        services.AddScoped<ICurrentUserContextSetter, CurrentUserContextSetter>();
        services.AddScoped<CircuitHandler, UserSessionCircuitHandler>();
        return services;
    }

    private static void AddFusionService(this IServiceCollection services)
    {
        var fusion = services.AddFusion();
        fusion.AddService<IUserSessionTracker, UserSessionTracker>();
        fusion.AddService<IOnlineUserTracker, OnlineUserTracker>();
    }


    private static IServiceCollection AddServices(this IServiceCollection services)
    {
        services.AddSingleton<PicklistService>()
            .AddSingleton<IPicklistService>(sp =>
            {
                var service = sp.GetRequiredService<PicklistService>();
                service.Initialize();
                return service;
            });

        return services.AddSingleton<ISerializer, SystemTextJsonSerializer>()
            .AddScoped<IValidationService, ValidationService>()
            .AddScoped<IDateTime, DateTimeService>()
            .AddScoped<IExcelService, ExcelService>()
            .AddScoped<IUploadService, UploadService>()
            .AddScoped<IPDFService, PDFService>()
            .AddTransient<IDocumentOcrJob, DocumentOcrJob>();
    }


}
