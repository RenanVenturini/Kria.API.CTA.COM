using Kria.Api.Cta.Com.LIB.Entidades;
using Kria.Api.Cta.Com.LIB.Interface.DAO;
using Kria.Lib.BancoDeDados.Entidades;
using Kria.Lib.BancoDeDados.Interfaces;
using Microsoft.Extensions.DependencyInjection;

namespace Kria.Api.Cta.Com.LIB.DAO;

public class TAuxConcessionariasDao : ITAuxConcessionariasDao
{
    private readonly IBancoDeDados _bancoDeDados;
    readonly string _nomeTabela = nameof(TAuxConcessionarias);

    public TAuxConcessionariasDao(IServiceProvider serviceProvider)
    {
        using var scope = serviceProvider.CreateScope();
        var dBContext = scope.ServiceProvider.GetService<IDbContext>();
        _bancoDeDados = dBContext!.ObterConexaoBd();
    }

    public TAuxConcessionarias Obter(int codConcessionaria)
    {
        try
        {
            string query = $"Select * from {_nomeTabela} where CodConcessionaria = ?CodConcessionaria ";
            List<ParametroBD> parametros = new List<ParametroBD>()
                { new ParametroBD("?CodConcessionaria", codConcessionaria), };

            var resultado = _bancoDeDados.ObterListaTipada<TAuxConcessionarias>(query, parametros).FirstOrDefault();
            return resultado ?? new TAuxConcessionarias();
        }
        catch (Exception ex)
        {
            throw new Exception("Erro ao obter codigo da rodovia");
        }
    }

    public TAuxConcessionarias Obter()
    {
        try
        {
            string query = $"Select * from {_nomeTabela} ";
            List<ParametroBD> parametros = new List<ParametroBD>();
             
            var resultado = _bancoDeDados.ObterListaTipada<TAuxConcessionarias>(query, parametros).FirstOrDefault();
            return resultado ?? new TAuxConcessionarias();
        }
        catch (Exception ex)
        {
            throw new Exception("Erro ao obter codigo da concessionaria");
        }
    }
}