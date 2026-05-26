using Kria.Api.Cta.Com.LIB.Entidades.Dto;

namespace Kria.Api.Cta.Com.LIB.Interface.BLL;

public interface IMapeamentoBll
{
    public InformacoesLocalizacaoDto ObterInformacoesLocalizacao(double latitude, double longitude);
    public GeoLocalizacaoRodovia DadosGeoLocalizacaoRodovia(double latitude, double longitude);
}
