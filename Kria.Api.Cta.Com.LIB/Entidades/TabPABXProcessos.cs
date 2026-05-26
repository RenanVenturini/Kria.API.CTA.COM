namespace Kria.Api.Cta.Com.LIB.Entidades;

public class TabPABXProcessos
{
    public int NumProcesso { get; set; }
    public int? CodTipoProcesso { get; set; }
    public int? CodDetalhe { get; set; }
    public DateTime? DataInicio { get; set; }
    public DateTime? DataFim { get; set; }
    public string? UsuarioID { get; set; }
    public int? TipoTelId { get; set; }
    public string? DddID { get; set; }
    public string? TelefoneID { get; set; }
    public string? Ramal { get; set; }
    public string? PlacaVeiculo { get; set; }
    public string? MarcaModelo { get; set; }
    public string? CorVeiculo { get; set; }
    public string? Protocolo { get; set; }
    public int? CodConcessionaria { get; set; }
    public string? Observacao { get; set; }
    public string? UserINS { get; set; }
    public DateTime? DataINS { get; set; }
    public string? UserMod { get; set; }
    public DateTime? DataMod { get; set; }
    public string? UserEnc { get; set; }
    public DateTime? DataEnc { get; set; }
}
