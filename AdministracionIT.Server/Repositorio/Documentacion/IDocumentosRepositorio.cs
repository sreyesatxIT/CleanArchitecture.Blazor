
using CleanArchitecture.Blazor.Application.ATXModels;
using CleanArchitecture.Blazor.Application.ATXModels.AdministracionIT;

namespace AdministracionIT.Server.Repositorio.Documentacion;

public interface IDocumentosRepositorio
{
    Task<List<MensajeRespuestaApi>> IngresoDocumentoPath(DTOIngresoDocumento itemRequest);

    Task<List<ConsultaArchivosDTO>> ConsultarListadoArchivos(ConsultaListadoArchivosRequest categorizacion);
}

