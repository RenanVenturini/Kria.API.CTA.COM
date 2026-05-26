using Kria.Api.Cta.Com.LIB.Entidades;
using Kria.Api.Cta.Com.LIB.Interface.DAO;
using Kria.Lib.BancoDeDados.Entidades;
using Kria.Lib.BancoDeDados.Interfaces;
using Microsoft.Extensions.DependencyInjection;

namespace Kria.Api.Cta.Com.LIB.DAO;

public class TAuxOrigemProcessosDao : ITAuxOrigemProcessosDao
{
    private readonly IBancoDeDados _bancoDeDados;
    private readonly string _nomeTabela = nameof(TAuxOrigemProcessos);
    private readonly IDMLDAO<TAuxOrigemProcessos>? _tAuxOrigemProcessos;

    public TAuxOrigemProcessosDao(IServiceProvider serviceProvider, IDMLDAO<TAuxOrigemProcessos>? tAuxOrigemProcessos)
    {
        using var scope = serviceProvider.CreateScope();
        var dBContext = scope.ServiceProvider.GetService<IDbContext>();
        _bancoDeDados = dBContext!.ObterConexaoBd();
        _tAuxOrigemProcessos = tAuxOrigemProcessos;
        
    }
    public TAuxOrigemProcessos ObterOrigemProcessos(string origem)
    {
        try
        {
            string query = $"SELECT * FROM {_nomeTabela} WHERE Origem = ?Origem ";

            List<ParametroBD> parametros = new List<ParametroBD>()
            {
                new ParametroBD("?Origem", origem),
            };
            
            var retorno = _bancoDeDados.ObterListaTipada<TAuxOrigemProcessos>(query, parametros).FirstOrDefault();
            return retorno ?? new TAuxOrigemProcessos();
        }
        catch (Exception ex)
        {
            throw new Exception("Erro ao Obter TAuxOrigemProcessos");
        }
    }
}