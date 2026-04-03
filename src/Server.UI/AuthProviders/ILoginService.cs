using CleanArchitecture.Blazor.Application.ATXModels.DTOUsuarios;

namespace CleanArchitecture.Blazor.Server.UI.AuthProviders;

public interface ILoginService
{
    Task Login(UserTokenDTO token);
    Task Logout();
   
}
