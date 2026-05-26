using Kria.Api.Cta.Com.LIB.Entidades.Dto;

namespace Kria.Api.Cta.Com.LIB.Interface.DAO;

public interface IGeoLocalizacaoLatLongUltils
{
    GeoLocalizacaoDto ConverterPosicaoRodoviaParaGeolocalizacao(PosicaoNaRodoviaDto Posicao);

    PosicaoNaRodoviaDto ConverterGeoLocalizacaoParaPosicaoRodovia(GeoLocalizacaoDto Localizacao);

    double CalculaDistanciaEmMetros(
        double latitudeInicial,
        double longitudeInicial,
        double latitudeFinal,
        double longitudeFinal);

    double CalculaDistanciaEmKM(
        double latitudeInicial,
        double longitudeInicial,
        double latitudeFinal,
        double LongitudeFinal);
}