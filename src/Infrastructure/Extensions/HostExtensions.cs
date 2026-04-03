using Microsoft.Extensions.Hosting;

namespace CleanArchitecture.Blazor.Infrastructure.Extensions;
public static class HostExtensions
{
    public static async Task InitializeDatabaseAsync(this IHost host)
    {
        using var scope = host.Services.CreateScope();

        var initializer = scope.ServiceProvider
            .GetRequiredService<ApplicationDbContextInitializer>();

        await initializer.InitialiseAsync().ConfigureAwait(false);
    }
}
