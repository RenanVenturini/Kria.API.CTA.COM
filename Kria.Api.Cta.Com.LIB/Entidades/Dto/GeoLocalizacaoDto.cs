namespace Kria.Api.Cta.Com.LIB.Entidades.Dto;

public class GeoLocalizacaoDto
{
    public double Latitude { get; set; }

    public double Longitude { get; set; }

    public double DistanciaMinima { get; set; }

    public double AngINI { get; set; }

    public bool PosicaoCalculada { get; set; }

    public GeoLocalizacaoDto(double latitude, double longitude, double distanciaMinima = 0.001)
    {
        this.Latitude = latitude;
        this.Longitude = longitude;
        this.DistanciaMinima = distanciaMinima;
    }
}