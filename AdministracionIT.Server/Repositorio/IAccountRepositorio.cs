

using CleanArchitecture.Blazor.Application.ATXModels.Login;

namespace AdministracionIT.Server.Repositorio
{
    public interface IAccountRepositorio
    {
        Task<LoginResponse> LoginAsync(string url, LoginRequest itemLogin);
    }
}