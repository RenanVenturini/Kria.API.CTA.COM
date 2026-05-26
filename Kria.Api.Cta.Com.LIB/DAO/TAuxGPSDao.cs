using System.Globalization;
using Kria.Api.Cta.Com.LIB.Entidades;
using Kria.Api.Cta.Com.LIB.Entidades.Dto;
using Kria.Api.Cta.Com.LIB.Interface.DAO;
using Kria.Lib.BancoDeDados.Entidades;
using Kria.Lib.BancoDeDados.Interfaces;
using Microsoft.Extensions.DependencyInjection;

namespace Kria.Api.Cta.Com.LIB.DAO
{
    public class TAuxGPSDao : ITAuxGpsDao
    {
        private readonly IBancoDeDados _bancoDeDados;
        readonly string _nomeTabela = nameof(TAuxGPS);

        public TAuxGPSDao(IServiceProvider serviceProvider)
        {
            using var scope = serviceProvider.CreateScope();
            var dBContext = scope.ServiceProvider.GetService<IDbContext>();
            _bancoDeDados = dBContext!.ObterConexaoBd();
        }

        public TAuxGPS ObterConcessionaria(int codRodovia, int codSentido, int km, float latitude, float longitude)
        {
            try
            {
                string query = $"Select * from {_nomeTabela} where CodRodovia = ?CodRodovia and CodSentido = ?CodSentido and KM = ?KM and Latitude = ?Latitude and Longitude = ?Longitude ";


                List<ParametroBD> parametros = new List<ParametroBD>()
                {
                    new ParametroBD("?CodRodovia", codRodovia),
                    new ParametroBD("?CodSentido", codSentido),
                    new ParametroBD("?KM", km),
                    new ParametroBD("?Latitude", latitude),
                    new ParametroBD("?Longitude", longitude),
                };

                var resultado = _bancoDeDados.ObterListaTipada<TAuxGPS>(query, parametros).FirstOrDefault();

                return resultado ?? new TAuxGPS();

            }
            catch (Exception ex)
            {
                throw new Exception("Erro ao obter codigo da rodovia");
            }
        }

        public List<TauxMapemanetoGpsDto> ObterPossicaoGpsRodovia()
        {
            try
            {
                string query = @" 
                               SELECT
                                  tag.*
                                , tar.CodSentAsc
                                , tar.CodSentDesc
                                , tar.SiglaRodovia
                                , tag.CodConcessionaria AS CodConcessionaria
                                , tc.Concessionaria
                            FROM
                                TAuxGPS tag
                            INNER JOIN TAuxRodovias tar
                                ON tar.CodConcessionaria = tag.CodConcessionaria
                               AND tar.CodRodovia = tag.CodRodovia
                            LEFT JOIN TauxConcessionarias tc
                                ON tc.CodConcessionaria = tag.CodConcessionaria
                            ORDER BY
                                  tar.CodConcessionaria
                                , tag.CodRodovia
                                , tag.CodSentido
                                , tag.KM
                                , tag.MT;
                            SELECT
                                  tag.*
                                , tar.CodSentAsc
                                , tar.CodSentDesc
                                , tar.SiglaRodovia
                                , tag.CodConcessionaria AS CodConcessionaria
                                , tc.Concessionaria
                            FROM
                                TAuxGPS tag
                            INNER JOIN TAuxRodovias tar
                                ON tar.CodConcessionaria = tag.CodConcessionaria
                               AND tar.CodRodovia = tag.CodRodovia
                            LEFT JOIN TauxConcessionarias tc
                                ON tc.CodConcessionaria = tag.CodConcessionaria
                            ORDER BY
                                  tar.CodConcessionaria
                                , tag.CodRodovia
                                , tag.CodSentido
                                , tag.KM
                                , tag.MT;
                            ";

                var resultado = _bancoDeDados.ObterListaTipada<TauxMapemanetoGpsDto>(query).ToList();
                return resultado ?? new();
            }
            catch (Exception ex)
            {
                throw new Exception("Erro ao obter codigo da rodovia");
            }
        }
    }
}
