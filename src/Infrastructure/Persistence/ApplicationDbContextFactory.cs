using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using Microsoft.Extensions.Configuration;
using System.IO;

namespace CleanArchitecture.Blazor.Infrastructure.Persistence;

public class ApplicationDbContextFactory
    : IDesignTimeDbContextFactory<ApplicationDbContext>
{
    public ApplicationDbContext CreateDbContext(string[] args)
    {
        // Ruta explícita al startup project
        var basePath = Path.Combine(
            Directory.GetCurrentDirectory(),
            "src",
            "Server.UI"
        );

        var configuration = new ConfigurationBuilder()
            .SetBasePath(basePath)
            .AddJsonFile("appsettings.json", optional: false)
            .Build();

        // 👇 OJO AQUÍ
        var connectionString =
            configuration["DatabaseSettings:DefaultConnection"];

        if (string.IsNullOrWhiteSpace(connectionString))
            throw new InvalidOperationException(
                "DatabaseSettings:DefaultConnection no está configurado.");

        var optionsBuilder = new DbContextOptionsBuilder<ApplicationDbContext>();

        optionsBuilder.UseSqlServer(
            connectionString,
            b => b.MigrationsAssembly("CleanArchitecture.Blazor.Migrators.MSSQL")
        );

        return new ApplicationDbContext(optionsBuilder.Options);
    }
}
