

using CleanArchitecture.Blazor.Application.ATXModels.DTOUsuarios;

namespace AdministracionIT.Server.Repositorio.Autorizacion
{
    public interface IRepositorioUsuarioRepositorio
    {
        Task Crearusuario(UserDTO usuarioDto);
    }
}
