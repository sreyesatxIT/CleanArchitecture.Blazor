using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CleanArchitecture.Blazor.Application.ATXModels.AdministracionIT;
public class ConsultaArchivosDTO
{
    public string doc_tipo_numero { get; set; }
    public string doc_nombre_Documento { get; set; }
    public string doc_formatoarchivo { get; set; }
    public string doc_estado { get; set; }
    public string doc_Fecha_creacion { get; set; }
    public string doc_usuario { get; set; }
    public string doc_documento_path { get; set; }

        
}
