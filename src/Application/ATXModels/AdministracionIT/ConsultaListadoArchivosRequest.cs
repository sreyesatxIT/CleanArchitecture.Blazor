using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CleanArchitecture.Blazor.Application.ATXModels.AdministracionIT;
public class ConsultaListadoArchivosRequest
{
    private string? _doc_tipo_numero;
    private string? _formatodoc;
    private string? _NombreDocumento;

    public string idempresa { get; set; } = string.Empty;

    public string? doc_tipo_numero
    {
        get => _doc_tipo_numero;
        set => _doc_tipo_numero = string.IsNullOrWhiteSpace(value) ? null : value;
    }

    public string? formatodoc
    {
        get => _formatodoc;
        set => _formatodoc = string.IsNullOrWhiteSpace(value) ? null : value;
    }

    public string? NombreDocumento
    {
        get => _NombreDocumento;
        set => _NombreDocumento = string.IsNullOrWhiteSpace(value) ? null : value;
    }
}

