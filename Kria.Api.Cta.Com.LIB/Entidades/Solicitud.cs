using System.Text.Json.Serialization;
using Kria.Api.Cta.Com.LIB.Entidades.Dto;

namespace Kria.Api.Cta.Com.LIB.Entidades;

public class Solicitud
{
    public string? TipoAtencion { get; set; }
    public string? NombreConductor { get; set; }
    public string? TipoDocumento { get; set; }
    public string? NumeroDocumento { get; set; }
    public string? Telefono { get; set; }
    public string? Correo { get; set; }
    public string? ProdutoRelacionado { get; set; }
    public string? TemaRelacionado { get; set; }
    public string? Mensaje { get; set; }
    public int? NumProcesso { get; set; }
    public string? Origen { get; set; }
    public string? OrigenDocumento { get; set; }
    public string? Placa { get; set; }
    public UsuarioEsDto? Usuario { get; set; }
    
}