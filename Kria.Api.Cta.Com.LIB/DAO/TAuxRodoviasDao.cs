using Kria.Api.Cta.Com.LIB.Entidades;
using Kria.Api.Cta.Com.LIB.Interface.DAO;
using Kria.Lib.BancoDeDados.Entidades;
using Kria.Lib.BancoDeDados.Interfaces;
using Microsoft.Extensions.DependencyInjection;

namespace Kria.Api.Cta.Com.LIB.DAO;

public class TAuxRodoviasDao : ITauxRodoviasDao
{
    
    private readonly IBancoDeDados _bancoDeDados;
    readonly string _nomeTabela = nameof(TAuxRodovias);

    public TAuxRodoviasDao(IServiceProvider serviceProvider)
    {
        using var scope = serviceProvider.CreateScope();
        var dBContext = scope.ServiceProvider.GetService<IDbContext>();
        _bancoDeDados = dBContext!.ObterConexaoBd();
    }
    
    public TAuxRodovias ObterNumeroDaRodovia(string siglaRodovia)
    {
        try
        {
            string query = $"Select * from {_nomeTabela} WHERE SiglaRodovia = '?SiglaRodovia' ";
           
            List<ParametroBD> parametros = new List<ParametroBD>()
            {
                new ParametroBD("?SiglaRodovia", siglaRodovia)
            };
            
            var resultado = _bancoDeDados.ObterListaTipada<TAuxRodovias>(query, parametros).FirstOrDefault();

            return resultado ?? new TAuxRodovias();

        }catch (Exception ex)
        {
            throw new Exception("Erro ao obter o número da rodovia");
        }
    }
    public TAuxRodovias ObterCodRodoviaCentralizado(int codRodovia, float kmInicial)
    {
        try
        {
            string query = $"Select * from {_nomeTabela} WHERE CodRodovia = ?CodRodovia and KmInicial = ?KmInicial ";

            List<ParametroBD> parametros = new List<ParametroBD>()
            {
                new ParametroBD("?CodRodovia", codRodovia),
                new ParametroBD("?KmInicial", kmInicial),
            };

            var resultado = _bancoDeDados.ObterListaTipada<TAuxRodovias>(query, parametros).FirstOrDefault();

            return resultado ?? new TAuxRodovias();

        }
        catch (Exception ex)
        {
            throw new Exception("Erro ao obter o número da rodovia");
        }
    }
}