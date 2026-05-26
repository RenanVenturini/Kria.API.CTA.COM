using Kria.Api.Cta.Com.LIB.BLL;
using Kria.Api.Cta.Com.LIB.DAO;
using Kria.Api.Cta.Com.LIB.Dapper;
using Kria.Api.Cta.Com.LIB.Entidades;
using Kria.Api.Cta.Com.LIB.Interface.BLL;
using Kria.Api.Cta.Com.LIB.Interface.DAO;
using Kria.Api.Cta.Com.LIB.Ultils;
using Kria.Api.Cta.Com.LIB.Ultils.Log;
using Kria.Lib.BancoDeDados.Interfaces;
using Kria.Lib.Mapeamento.BLL;
using Mysqlx.Crud;
using Oracle.ManagedDataAccess.Client;
using System.Data.Common;
using System.Data.SqlClient;

namespace Kria.Api.Cta.Com
{
    public static class DependencyInjection
    {
        public static void AddLib(this IServiceCollection services)
        {
            services.AddScoped<IDbContext, DbContext>();
            services.AddScoped(typeof(IDMLDAO<>), typeof(DMLDAO<>));
            services.AddScoped<IRetornoBll, RetornoBll>();

            services.AddScoped<ITsysCodigosDao, TsysCodigosDao>();
            services.AddScoped<ITSysNumProcDao, TSysNumProcDao>();
            services.AddScoped<ITabProcessosDao, TabProcessosDao>();
            services.AddScoped<ITabUsuariosDao, TabUsuariosDao>();
            services.AddScoped<ITAuxRacaCorDao, TAuxRacaCorDao>();

            services.AddScoped<ILogBll, LogBll>();
            services.AddScoped<ILogDao, LogDao>();

            services.AddScoped<ITabProcRelBll, TabProcRelBll>();
            services.AddScoped<ITabProcRelDao, TabProcRelDao>();

            services.AddScoped<ICadastrarProcessoBll, CadastrarProcessoBll>();
            services.AddScoped<IConsultaBll, ConsultarBll>();
            services.AddScoped<IObterBll, ObterProcessoBll>();

            services.AddScoped<ITauxRodoviasDao, TAuxRodoviasDao>();
            services.AddScoped<ITAuxDetalhamentoDao, TAuxDetalhamentoDao>();
            services.AddScoped<ITAuxOrigemProcessosDao, TAuxOrigemProcessosDao>();

            services.AddScoped<IBancoDeDados>(sp =>
            {
                var dbContext = sp.GetRequiredService<IDbContext>();
                return dbContext.ObterConexaoBd();
            });

            services.AddScoped<MapeamentoBLL>();
            services.AddScoped<IMapeamentoBll, MapeamentoBll>();

            services.AddScoped<ITAuxGpsDao, TAuxGPSDao>();
            services.AddScoped<ITAuxConcessionariasDao, TAuxConcessionariasDao>();

            services.AddScoped<IGeoLocalizacaoLatLongUltils, GeoLocalizacaoLatLongUltils>();

            services.AddScoped<IDapper, DapperExecutar>();

            services.AddScoped<ILogDisc, LogDisc>();
            services.AddScoped<IConvertString, ConvertString>();

            services.AddScoped<DbConnection>(sp =>
            {
                var cfg = sp.GetRequiredService<IConfiguration>();
                var provider = (cfg["ConnectionStrings:Provider"] ?? "SqlServer").ToLowerInvariant();
                var cs = cfg.GetConnectionString("DefaultConnection");

                return provider switch
                {
                    "oracle" => new OracleConnection(cs),
                    "sqlserver" => new SqlConnection(cs),
                    "sqlclient" => new SqlConnection(cs),
                    _ => throw new InvalidOperationException($"Provider inválido: {provider}")
                };
            });

        }
    }
}