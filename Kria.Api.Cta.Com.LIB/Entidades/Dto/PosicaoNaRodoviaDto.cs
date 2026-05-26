namespace Kria.Api.Cta.Com.LIB.Entidades.Dto;

public class PosicaoNaRodoviaDto
{
    public int CodRodovia { get; set; }

    public int CodRodPista { get; set; }

    public int CodSentido { get; set; }

    public float KMMT { get; set; }

    public float KMMTAnterior { get; set; }

    public bool PosicaoCalculada { get; set; }
    
    public int? CodConcessionaria { get; set; }
    public string? SiglaRodovia { get; set; }
    public string? Concessionaria { get; set; }


    public PosicaoNaRodoviaDto()
    {
    }

    public PosicaoNaRodoviaDto(int codRodovia, int codSentido, float kmMT)
    {
        this.CodRodovia = codRodovia;
        this.CodSentido = codSentido;
        this.KMMT = kmMT;
    }
}