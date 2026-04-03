using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CleanArchitecture.Blazor.Application.ATXModels.AdministracionIT;
public class DTOIngresoDocumento
{
    public string idempresa { get; set; }
    public string doc_tipo_numero { get; set; }
    public string formatodoc { get; set; }
    public string? NombreDocumento { get; set; }
    public string? documentoPath { get; set; }
    public string? doc_usuario { get; set; }
}