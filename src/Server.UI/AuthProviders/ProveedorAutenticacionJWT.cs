using System.IdentityModel.Tokens.Jwt;
using System.Net.Http.Headers;
using System.Security.Claims;
using Blazored.LocalStorage;
using Blazored.SessionStorage;
using CleanArchitecture.Blazor.Application.ATXModels.DTOUsuarios;
using CleanArchitecture.Blazor.Server.UI.Services.Repositorio;
using Microsoft.AspNetCore.Components.Authorization;
using Microsoft.AspNetCore.Components.Server.ProtectedBrowserStorage;

namespace CleanArchitecture.Blazor.Server.UI.AuthProviders;

public class ProveedorAutenticacionJWT : AuthenticationStateProvider, ILoginService
{
    private readonly HttpClient httpClient;
    private readonly IRepositorio repositorio;        
    private readonly ProtectedLocalStorage protectedStorage;

    public ProveedorAutenticacionJWT(
        ProtectedLocalStorage protectedStorage,
        HttpClient httpClient,
        IRepositorio repositorio)
    {
        this.protectedStorage = protectedStorage;
        this.httpClient = httpClient;
        this.repositorio = repositorio;
    }

    public static readonly string TOKENKEY = "TOKENKEY";
    public static readonly string EXPIRATIONTOKENKEY = "EXPIRATIONTOKENKEY";

    private AuthenticationState Anonimo =>
        new AuthenticationState(new ClaimsPrincipal(new ClaimsIdentity()));

    public override async Task<AuthenticationState> GetAuthenticationStateAsync()
    {
        var tokenResult = await protectedStorage.GetAsync<string>(TOKENKEY);
        if (!tokenResult.Success || string.IsNullOrEmpty(tokenResult.Value))
            return Anonimo;

        var expirationResult = await protectedStorage.GetAsync<string>(EXPIRATIONTOKENKEY);
        if (!expirationResult.Success)
        {
            await Limpiar();
            return Anonimo;
        }

        if (!DateTime.TryParse(expirationResult.Value, out var tiempoExpiracion))
        {
            await Limpiar();
            return Anonimo;
        }

        if (TokenExpirado(tiempoExpiracion))
        {
            await Limpiar();
            return Anonimo;
        }

        var token = tokenResult.Value;

        if (DebeRenovarToken(tiempoExpiracion))
        {
            token = await RenovarToken(token);
        }

        return ConstruirAuthenticationState(token);
    }

    private bool TokenExpirado(DateTime tiempoExpiracion)
        => tiempoExpiracion <= DateTime.UtcNow;

    private bool DebeRenovarToken(DateTime tiempoExpiracion)
        => tiempoExpiracion.Subtract(DateTime.UtcNow) < TimeSpan.FromMinutes(5);

    private async Task<string> RenovarToken(string token)
    {
        httpClient.DefaultRequestHeaders.Authorization =
            new AuthenticationHeaderValue("Bearer", token);

        var nuevoTokenResponse =
            await repositorio.Get<UserTokenDTO>("api/cuentas/RenovarToken");

        var nuevoToken = nuevoTokenResponse.Response!;

        await protectedStorage.SetAsync(TOKENKEY, nuevoToken.Token);
        await protectedStorage.SetAsync(
            EXPIRATIONTOKENKEY,
            nuevoToken.Expiration.ToString()
        );

        return nuevoToken.Token;
    }

    private AuthenticationState ConstruirAuthenticationState(string token)
    {
        httpClient.DefaultRequestHeaders.Authorization =
            new AuthenticationHeaderValue("Bearer", token);

        var claims = new JwtSecurityTokenHandler()
            .ReadJwtToken(token)
            .Claims;

        return new AuthenticationState(
            new ClaimsPrincipal(new ClaimsIdentity(claims, "jwt")));
    }

    public async Task Login(UserTokenDTO tokenDTO)
    {
        await protectedStorage.SetAsync(TOKENKEY, tokenDTO.Token);
        await protectedStorage.SetAsync(
            EXPIRATIONTOKENKEY,
            tokenDTO.Expiration.ToString()
        );

        NotifyAuthenticationStateChanged(
            Task.FromResult(ConstruirAuthenticationState(tokenDTO.Token)));
    }

    public async Task Logout()
    {
        await Limpiar();
        NotifyAuthenticationStateChanged(Task.FromResult(Anonimo));
    }

    private async Task Limpiar()
    {
        await protectedStorage.DeleteAsync(TOKENKEY);
        await protectedStorage.DeleteAsync(EXPIRATIONTOKENKEY);
        httpClient.DefaultRequestHeaders.Authorization = null;
    }
}
