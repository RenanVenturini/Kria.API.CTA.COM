using System.Drawing;

namespace Kria.Api.Cta.Com.LIB.Entidades.Dto;

public class ArestaMapa
{
    public int CodRodovia { get; set; }

    public int CodSentido { get; set; }

    public int CodRodPista { get; set; }

    public int CodLocPista { get; set; }

    public float KmMtInicial { get; set; }

    public float KmMtFinal { get; set; }

    public double LatitudeInicial { get; set; }

    public double LongitudeInicial { get; set; }

    public double LatitudeFinal { get; set; }

    public double LongitudeFinal { get; set; }

    public int CodSentidoAsc { get; set; }

    public int CodSentidoDesc { get; set; }

    public Point PontoInicial { get; set; }

    public Point PontoFinal { get; set; }

    public double AngINI { get; set; }
    
    public int? CodConcessionaria { get; set; }
    public string? SiglaRodovia { get; set; }
    public string? Concessionaria { get; set; }

}