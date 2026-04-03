using System.Data;
using CleanArchitecture.Blazor.Application.ATXModels;
using CleanArchitecture.Blazor.Application.ATXModels.AdministracionIT;
using Dapper;



namespace AdministracionIT.Server.Repositorio.Documentacion;

public class DocumentosRepositorio : IDocumentosRepositorio
{
    private readonly DapperContext _dbContext;
    public DocumentosRepositorio(DapperContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task<List<MensajeRespuestaApi>> IngresoDocumentoPath(DTOIngresoDocumento itemRequest)
    {
        List<MensajeRespuestaApi> Lista = new List<MensajeRespuestaApi>();
        try
        {
            var connection = _dbContext.CreateConnection();

            var parametros = new DynamicParameters();
            parametros.Add("idempresa", itemRequest.idempresa);
            parametros.Add("doc_tipo_numero", itemRequest.doc_tipo_numero);
            parametros.Add("formatodoc", itemRequest.formatodoc);
            parametros.Add("NombreDocumento", itemRequest.NombreDocumento);
            parametros.Add("documentoPath", itemRequest.documentoPath);
            parametros.Add("doc_usuario", itemRequest.doc_usuario);
            await connection.ExecuteScalarAsync<int>("Sp_IngresaDocumentoPath", parametros, commandType: CommandType.StoredProcedure);
            //var retorno = await connection.ExecuteScalarAsync("Sp_IngresaDocumentoPath", parametros, commandType: CommandType.StoredProcedure);

            MensajeRespuestaApi Respuesta = new MensajeRespuestaApi();
            Respuesta.exito = 1;
            Respuesta.mensaje = "";
            Lista.Add(Respuesta);
        }
        catch (Exception ex)
        {
            return Lista;
        }
        return Lista;
    }

    public async Task<List<ConsultaArchivosDTO>> ConsultarListadoArchivos(ConsultaListadoArchivosRequest categorizacion)
    {
        List<ConsultaArchivosDTO> Lista = new List<ConsultaArchivosDTO>();
        try
        {
            var connection = _dbContext.CreateConnection();

            var parametros = new DynamicParameters();
            parametros.Add("idempresa", categorizacion.idempresa);
            parametros.Add("doc_tipo_numero", categorizacion.doc_tipo_numero);
            parametros.Add("formatodoc", categorizacion.formatodoc);
            parametros.Add("NombreDocumento", categorizacion.NombreDocumento);
            var retorno = await connection.QueryAsync<ConsultaArchivosDTO>("Sp_ConsultaArchivos", parametros, commandType: CommandType.StoredProcedure);
            Lista = retorno.ToList();

        }
        catch (Exception ex)
        {
            return Lista;
        }
        return Lista;
    }
}
