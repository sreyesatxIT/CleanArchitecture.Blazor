using CleanArchitecture.Blazor.Application.ATXModels.DTOUsuarios;

namespace AdministracionIT.Server.Correos;

public interface IEmailSenderService
{
    Task<bool> SenderEmailAsync(RestablecerClaveDTO request, string username);
}
