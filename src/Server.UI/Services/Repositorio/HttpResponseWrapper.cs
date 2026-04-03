using System.Net;

namespace CleanArchitecture.Blazor.Server.UI.Services.Repositorio;

public class HttpResponseWrapper<T>
{
    public HttpResponseWrapper(T? response, bool error, HttpResponseMessage httpResponseMessage) {
        Response = response;
        Error = error;
        HttpResponseMessage = httpResponseMessage;
    }

    public bool Error { get; set; }
    public T? Response { get; set; }
    public HttpResponseMessage HttpResponseMessage { get; set; }

    public async Task<string?> ObtenerMensajeError()
    {
        if(!Error)
        {
            return null;
        }

        var codigoEstatus = HttpResponseMessage.StatusCode;

        if (codigoEstatus == HttpStatusCode.NotFound)
        {
            return "recurso no encontrado";
        }
        else if (codigoEstatus == HttpStatusCode.BadRequest)
        {
            return await HttpResponseMessage.Content.ReadAsStringAsync();
        }else if (codigoEstatus == HttpStatusCode.Unauthorized)
        {
            return "Usuario no autorizado";
        }else if(codigoEstatus == HttpStatusCode.Forbidden)
        {
            return "No se tiene permisos para realizar esta acción";
        }
        else
        {
            return "Ha ocurrido un error inesperado";
        }

    }
}
