namespace Kria.Api.Cta.Com.LIB.Entidades;

public class TAuxDetalhamento
{
    public int? CodDetalhe { get; set; } = null!;
    public int? CodTipoProcesso { get; set; } = null!;
    public string? Detalhe { get; set; }
    public short? DiaMaxResp { get; set; }
    public short? HoraMaxResp { get; set; }
    public short? MinMaxResp { get; set; }
    public short? ChamadaPadrao { get; set; }
    public short? RegistraUsuario { get; set; }
    public short? RegistraPraca { get; set; }
    public short? RegistraRodovia { get; set; }
    public short? RegistraOrigem { get; set; }
    public short? DiaMaxRespOuv { get; set; }
    public short? DiaMaxRespEnc { get; set; }
    public int? CodOrigemPadrao { get; set; }
    public int? CodTipoOcorrencia { get; set; }
    public int? RelGrupo1 { get; set; }
    public int? RelGrupo2 { get; set; }
    public string? RelClass1 { get; set; }
    public string? RelClass2 { get; set; }
    public int? CodExport { get; set; }
    public short? Ativo { get; set; }
    public int? CodAreaRespPadrao { get; set; }
    public short? RegistraAreaResp { get; set; }
    public string? VerifEventos { get; set; }
    public int? CodProtocolo { get; set; }
    public short? ChamadaCCO { get; set; }
    public short? RegistraElogio { get; set; }
    public short? RegistraCargaExc { get; set; }
    public int? CodRespPadraoDet { get; set; }
    public int? RespPerm { get; set; }
    public int? CodTipoPrazoCTA { get; set; }
    public int? CodTipoPrazoENC { get; set; }
    public int? CodTipoPrazoOUV { get; set; }
    public int? CodTipoPrazoOUV2 { get; set; }
    public short? DiaMaxRespOuv2 { get; set; }
}