using Kria.Api.Cta.Com.LIB.Entidades;
using Kria.Api.Cta.Com.LIB.Interface.DAO;
using Kria.Lib.BancoDeDados.Entidades;
using Kria.Lib.BancoDeDados.Interfaces;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.Extensions.DependencyInjection;

namespace Kria.Api.Cta.Com.LIB.DAO;

public class TAuxRacaCorDao : ITAuxRacaCorDao
{
    private readonly IBancoDeDados _bancoDeDados;
    readonly string _nomeTabela = nameof(TAuxRacaCor);
    private readonly IDMLDAO<TAuxRacaCor>? _tAuxRacaCor;

    public TAuxRacaCorDao(IServiceProvider serviceProvider, IDMLDAO<TAuxRacaCor>? tAuxRacaCor1)
    {
        using var scope = serviceProvider.CreateScope();
        var dBContext = scope.ServiceProvider.GetService<IDbContext>();
        _bancoDeDados = dBContext!.ObterConexaoBd();
        _tAuxRacaCor = tAuxRacaCor1;
    }

    public int ObterUltimoId()
    {
        try
        {
            string query = $"SELECT MAX(CodRacaCor) FROM {_nomeTabela}";
            var maxId = _bancoDeDados.ObterUnicoValor(query.ToString());

            if (string.IsNullOrEmpty(maxId?.ToString())) maxId = 0;

            return Convert.ToInt32(maxId);
        }
        catch (Exception)
        {
            return 0;
        }
    }
    
    public TAuxRacaCor ObterCorRaca(string racaCor)
    {
        try
        {
            string query = $"SELECT * FROM {_nomeTabela} WHERE RACACOR = ?racaCor ";

            List<ParametroBD> parametros = new List<ParametroBD>()
            {
                new ParametroBD("?racaCor", racaCor),
            };
            
            var auxDetalhamento = _bancoDeDados.ObterListaTipada<TAuxRacaCor>(query, parametros).FirstOrDefault();
            return auxDetalhamento ?? new TAuxRacaCor();
        }
        catch (Exception ex)
        {
            throw new Exception("Erro ao Obter Codigo Raca Cor");
        }
    }
    
    public TAuxRacaCor InserirRacaCor(TAuxRacaCor auxRacaCor)
    {
        return _tAuxRacaCor?.Inserir(auxRacaCor) ?? new TAuxRacaCor();
    }
}