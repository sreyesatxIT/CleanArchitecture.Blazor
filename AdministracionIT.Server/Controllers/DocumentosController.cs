using AdministracionIT.Server.Repositorio.Documentacion;
using CleanArchitecture.Blazor.Application.ATXModels.AdministracionIT;
using Microsoft.AspNetCore.Mvc;

namespace AdministracionIT.Server.Controllers;

[ApiController]
[Route("api/[controller]")]
public class DocumentosController : Controller
{
    private readonly IWebHostEnvironment _env;
    private readonly IDocumentosRepositorio _documentosRepositorio;

    private const string BasePath = @"C:\DocumentosISO";

    public DocumentosController(
        IWebHostEnvironment env,
        IDocumentosRepositorio documentosRepositorio)
    {
        _env = env;
        _documentosRepositorio = documentosRepositorio;
    }

    // ============================
    // UPLOAD
    // ============================
    [HttpPost("upload")]
    [RequestSizeLimit(50_000_000)]
    public async Task<IActionResult> Upload(
        [FromForm] IFormFile archivo,
        [FromForm] string nombreDocumento,
        [FromForm] string tipoNumero)
    {
        if (archivo == null || archivo.Length == 0)
            return BadRequest("Archivo no válido");

        var extensionesPermitidas = new[] { ".pdf", ".doc", ".docx" };
        var extension = Path.GetExtension(archivo.FileName).ToLowerInvariant();

        if (!extensionesPermitidas.Contains(extension))
            return BadRequest("Extensión no permitida");

        if (!Directory.Exists(BasePath))
            Directory.CreateDirectory(BasePath);

        var nombreFisico = $"{nombreDocumento}{extension}";
        var rutaCompleta = Path.Combine(BasePath, nombreFisico);

        using (var stream = new FileStream(rutaCompleta, FileMode.Create))
        {
            await archivo.CopyToAsync(stream);
        }

        var tipoDocumento = extension.TrimStart('.').ToUpperInvariant();

        var itemRequest = new DTOIngresoDocumento
        {
            idempresa = "ATX",
            doc_tipo_numero = tipoNumero,
            formatodoc = tipoDocumento,
            NombreDocumento = nombreDocumento,
            documentoPath = rutaCompleta,
            doc_usuario = "atxadmin"
        };

        var lista = await _documentosRepositorio.IngresoDocumentoPath(itemRequest);
        return Ok(lista);
    }

    // ============================
    // LISTADO
    // ============================
    [HttpPost("ListadoArchivos")]
    public async Task<IActionResult> ListadoArchivos(
        [FromBody] ConsultaListadoArchivosRequest itemRequest)
    {
        if (itemRequest == null)
            return BadRequest("Request vacío");

        var lista = await _documentosRepositorio.ConsultarListadoArchivos(itemRequest);
        return Ok(lista);
    }

    // ============================
    // PREVISUALIZAR
    // ============================
    [HttpGet("ver")]
    public IActionResult VerDocumento([FromQuery] string ruta)
    {
        if (string.IsNullOrWhiteSpace(ruta))
            return BadRequest();

        var fullPath = Path.GetFullPath(ruta);

        // 🔒 Seguridad: solo permitir archivos dentro de C:\DocumentosISO
        if (!fullPath.StartsWith(BasePath, StringComparison.OrdinalIgnoreCase))
            return Unauthorized();

        if (!System.IO.File.Exists(fullPath))
            return NotFound("Archivo no existe");

        var extension = Path.GetExtension(fullPath).ToLowerInvariant();

        var contentType = extension switch
        {
            ".pdf" => "application/pdf",
            ".doc" => "application/msword",
            ".docx" => "application/vnd.openxmlformats-officedocument.wordprocessingml.document",
            _ => "application/octet-stream"
        };

        var stream = new FileStream(fullPath, FileMode.Open, FileAccess.Read, FileShare.Read);

        return File(stream, contentType, enableRangeProcessing: true);
    }


    [HttpGet("ver-base64")]
    public IActionResult VerDocumentoBase64([FromQuery] string ruta)
    {
        if (string.IsNullOrWhiteSpace(ruta))
            return BadRequest("Ruta inválida");
            
        var fullPath = Path.GetFullPath(ruta);

        if (!fullPath.StartsWith(BasePath, StringComparison.OrdinalIgnoreCase))
            return Unauthorized();

        if (!System.IO.File.Exists(fullPath))
            return NotFound("Archivo no existe");

        var bytes = System.IO.File.ReadAllBytes(fullPath);
        var base64 = Convert.ToBase64String(bytes);

        var extension = Path.GetExtension(fullPath).ToLowerInvariant();

        var mimeType = extension switch
        {
            ".pdf" => "application/pdf",
            ".doc" => "application/msword",
            ".docx" => "application/vnd.openxmlformats-officedocument.wordprocessingml.document",
            _ => "application/octet-stream"
        };

        return Ok(new
        {
            MimeType = mimeType,
            Base64 = base64
        });
    }

}
