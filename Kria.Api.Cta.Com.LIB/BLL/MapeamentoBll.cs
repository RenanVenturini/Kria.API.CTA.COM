using Kria.Api.Cta.Com.LIB.Entidades.Dto;
using Kria.Api.Cta.Com.LIB.Interface.BLL;
using Kria.Api.Cta.Com.LIB.Interface.DAO;
using Kria.Api.Cta.Com.LIB.Ultils.Appsettings;
using Kria.Lib.BancoDeDados.Interfaces;
using Kria.Lib.Mapeamento.BLL;
using Kria.Lib.Mapeamento.Entidades;
using Microsoft.Extensions.DependencyInjection;
using System.Globalization;

namespace Kria.Api.Cta.Com.LIB.BLL
{
    public class MapeamentoBll : IMapeamentoBll
    {
        private readonly IBancoDeDados _bancoDeDados;
        private readonly MapeamentoBLL _mapeamentoBll;
        private readonly IGeoLocalizacaoLatLongUltils _geoLocalizacaoLatLongUltils;

        public MapeamentoBll(
            IServiceProvider serviceProvider,
            ITauxRodoviasDao tauxRodoviasDao,
            ITAuxGpsDao tauxGpsDao,
            ITAuxConcessionariasDao tauxConcessionariasDao,
            MapeamentoBLL mapeamentoBll, IGeoLocalizacaoLatLongUltils geoLocalizacaoLatLongUltils)
        {
            using var scope = serviceProvider.CreateScope();
            var dBContext = scope.ServiceProvider.GetService<IDbContext>();
            _bancoDeDados = dBContext!.ObterConexaoBd();
            _mapeamentoBll = mapeamentoBll;
            _geoLocalizacaoLatLongUltils = geoLocalizacaoLatLongUltils;
        }

        public GeoLocalizacaoRodovia DadosGeoLocalizacaoRodovia(double latitude, double longitude)
        {
            GeoLocalizacaoDto geolocalizacao = CriarGeoLocalizacaoDto(latitude, longitude);
            PosicaoNaRodoviaDto posicaoRodovia = _geoLocalizacaoLatLongUltils.ConverterGeoLocalizacaoParaPosicaoRodovia(geolocalizacao);

            return new()
            {
                geoLocalizacaoDto = geolocalizacao,
                posicaoNaRodoviaDto = posicaoRodovia,
            };
        }


        public InformacoesLocalizacaoDto ObterInformacoesLocalizacao(double latitude, double longitude)
        {
            PosicaoNaRodoviaDto posicaoRodovia = ObterPosicaoRodoviaComLatLong(latitude, longitude);
            var info = new InformacoesLocalizacaoDto()
            {
                Concessionaria = $"Concessionaria {posicaoRodovia.Concessionaria?.Trim() ?? "Não encontrada"}",
                Rodovia = $"Rodovia {posicaoRodovia.SiglaRodovia?.Trim() ?? "Não encontrada"}",
                Latitude = latitude,
                Longitude = longitude
            };

            return info;
        }

        private PosicaoNaRodoviaDto ObterPosicaoRodoviaComLatLong(double latitude, double longitude)
        {
            GeoLocalizacaoDto geolocalizacao = CriarGeoLocalizacaoDto(latitude, longitude);
            PosicaoNaRodoviaDto posicaoRodovia = _geoLocalizacaoLatLongUltils.ConverterGeoLocalizacaoParaPosicaoRodovia(geolocalizacao);
            return posicaoRodovia;
        }

        private static GeoLocalizacaoDto CriarGeoLocalizacaoDto(double latitude, double longitude)
        {
            double distanciaMinima = ObterDistanciaMinima();
            GeoLocalizacaoDto geolocalizacao = new(latitude, longitude, distanciaMinima);
            return geolocalizacao;
        }

        private static double ObterDistanciaMinima()
        {
            var configDistanciaMinima = PegarAppSettingsConfig.Obter("Processo", "DistanciaMinima");
            double distanciaMinima = double.TryParse(configDistanciaMinima, NumberStyles.Float | NumberStyles.AllowThousands, CultureInfo.InvariantCulture, out var valor) ? valor : 0.001;
            return distanciaMinima;
        }
    }
}