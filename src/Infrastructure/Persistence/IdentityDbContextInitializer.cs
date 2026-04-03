using System;
using System.Collections.Generic;
using System.Text;
using CleanArchitecture.Blazor.Domain.Identity;
using CleanArchitecture.Blazor.Infrastructure.Constants.Role;
using CleanArchitecture.Blazor.Infrastructure.Constants.User;

namespace CleanArchitecture.Blazor.Infrastructure.Persistence;
public class IdentityDbContextInitializer
{
    private readonly IdentitySqlLoginDbContext _context;
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly RoleManager<ApplicationRole> _roleManager;
    private readonly ILogger<IdentityDbContextInitializer> _logger;
    private readonly ApplicationDbContext _appContext;

    public IdentityDbContextInitializer(
        IdentitySqlLoginDbContext context,
        ApplicationDbContext appContext,
        UserManager<ApplicationUser> userManager,
        RoleManager<ApplicationRole> roleManager,
        ILogger<IdentityDbContextInitializer> logger)
    {
        _context = context;
        _appContext = appContext; // 👈 para leer TenantId
        _userManager = userManager;
        _roleManager = roleManager;
        _logger = logger;
    }

    public async Task InitialiseAsync()
    {
        if (_context.Database.IsRelational())
            await _context.Database.MigrateAsync();
    }

    //public async Task SeedAsync()
    //{
    //    await SeedRolesAsync();
    //    await SeedUsersAsync();
    //}

    //private async Task SeedRolesAsync()
    //{
    //    if (await _roleManager.RoleExistsAsync(RoleName.Admin)) return;

    //    var tenantId = (await _appContext.Tenants.FirstAsync()).Id;

    //    var adminRole = new ApplicationRole(RoleName.Admin)
    //    {
    //        Description = "Admin Group",
    //        TenantId = tenantId
    //    };

    //    var basicRole = new ApplicationRole(RoleName.Basic)
    //    {
    //        Description = "Basic Group",
    //        TenantId = tenantId
    //    };

    //    await _roleManager.CreateAsync(adminRole);
    //    await _roleManager.CreateAsync(basicRole);
    //}

    //private async Task SeedUsersAsync()
    //{
    //    if (_userManager.Users.Any()) return;

    //    var tenantId = (await _appContext.Tenants.FirstAsync()).Id;

    //    var admin = new ApplicationUser
    //    {
    //        UserName = UserName.Administrator,
    //        Email = "admin@example.com",
    //        EmailConfirmed = true,
    //        TenantId = tenantId,
    //        IsActive = true,
    //        Provider = "Local"
    //    };

    //    await _userManager.CreateAsync(admin, UserName.DefaultPassword);
    //    await _userManager.AddToRoleAsync(admin, RoleName.Admin);
    //}
}
