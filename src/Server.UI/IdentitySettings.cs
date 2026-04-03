using CleanArchitecture.Blazor.Application.Common.Interfaces.Identity;

namespace CleanArchitecture.Blazor.Server.UI;

public class IdentitySettings : IIdentitySettings
{
    public bool RequireDigit { get; init; } = true;
    public int RequiredLength { get; init; } = 6;
    public int MaxLength { get; init; } = 30;
    public bool RequireNonAlphanumeric { get; init; } = false;
    public bool RequireUpperCase { get; init; } = true;
    public bool RequireLowerCase { get; init; } = true;
    public int DefaultLockoutTimeSpan { get; init; } = 5;
}