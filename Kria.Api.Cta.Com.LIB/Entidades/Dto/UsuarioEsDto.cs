namespace Kria.Api.Cta.Com.LIB.Entidades.Dto;

public class UsuarioEsDto
{
    public string? Nombre { get; set; }
    public string? SiglaEstado { get; set; } // Uf
    public string? Sexo { get; set; }
    public string? Tratamiento { get; set; } // Sr., Sra., etc.
    public string? Calle { get; set; } // Logradouro
    public string? NumeroResidencia { get; set; }
    public string? CodigoPostal { get; set; } // Cep
    public string? Cpf { get; set; }
    public string? DocumentoIdentidad { get; set; } // Rg
    public string? RazaColor { get; set; } // RacaCor
    public string? Barrio  { get; set; }// Bairro
    public string? Ciudad { get; set; }
}