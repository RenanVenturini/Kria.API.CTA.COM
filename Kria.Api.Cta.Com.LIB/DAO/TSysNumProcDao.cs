using Kria.Api.Cta.Com.LIB.Entidades;
using Kria.Api.Cta.Com.LIB.Interface.DAO;
using Kria.Lib.BancoDeDados.Entidades;
using Kria.Lib.BancoDeDados.Interfaces;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.Extensions.DependencyInjection;

namespace Kria.Api.Cta.Com.LIB.DAO;

public class TSysNumProcDao : ITSysNumProcDao
{
    private readonly IBancoDeDados _bancoDeDados;
    readonly string _nomeTabela = nameof(TSysNumProc);

    public TSysNumProcDao(IServiceProvider serviceProvider)
    {
        using var scope = serviceProvider.CreateScope();
        var dBContext = scope.ServiceProvider.GetService<IDbContext>();
        _bancoDeDados = dBContext!.ObterConexaoBd();
    }

    public int ObterUltimoId()
    {
        try
        {
            var dataFormatada = DataFormatada(DateTime.Now.Year);
            string query = $"SELECT NumProxProc FROM {_nomeTabela} WHERE DataProcesso = '{dataFormatada}' ";
            var maxId = _bancoDeDados.ObterUnicoValor(query);
            var id = ValidaIdEValido(maxId);
            if (id == 0) return 0;
            
            return id;
        }
        catch (Exception)
        {
            throw new Exception("Erro ao obter o último id da sysnumproc");
        }
    }

    private static int ValidaIdEValido(object? maxId)
    {
        var id = int.TryParse(maxId.ToString(), out int novoIdInt) ? novoIdInt : 0;
        return id;
    }
    
    private static string DataFormatada(int anoAtual)
    {
        var dataInicial = new DateTime(anoAtual, 1, 1);
        string dataFormatada = dataInicial.ToString("yyyy-MM-dd HH:mm:ss.fff");
        return dataFormatada;
    }

    public int AtualizarUltimoId(int novoId)
    {
        try
        {
            int registroAtualizado = 0;

            var dataInicial = new DateTime(DateTime.Now.Year, 1, 1);
            string dataFormatada = dataInicial.ToString("yyyy-MM-dd HH:mm:ss.fff");

            string query = $"Update {_nomeTabela} SET NumProxProc = ?NumProxProc WHERE DataProcesso = ?DataProcesso ";

            List<ParametroBD> parametros = new List<ParametroBD>
            {
                new ParametroBD("?NumProxProc", novoId),
                new ParametroBD("?DataProcesso", dataFormatada)
            };

            registroAtualizado = _bancoDeDados.Atualizar(query, parametros);
            if (registroAtualizado != 0) return novoId;

            return registroAtualizado;
        }
        catch (Exception)
        {
            throw new Exception("Erro ao atualizar o id da syscodigo");
        }
    }

    public void InserirAnoNovoSeNaoExistir()
    {
        var dataInicial = new DateTime(DateTime.Now.Year, 1, 1);
        string dataFormatada = dataInicial.ToString("yyyy-MM-dd HH:mm:ss.fff");

        string query = $"SELECT DataProcesso FROM {_nomeTabela} WHERE DataProcesso = '{dataFormatada}' ";
        var dataProcesso = _bancoDeDados.ObterUnicoValor(query.ToString());

        if (dataProcesso == null)
        {
            string insertQuery = $"INSERT INTO {_nomeTabela} (DataProcesso, NumProxProc) VALUES ('{dataFormatada}', 1)";
            _bancoDeDados.Inserir(insertQuery, []);
        }
    }
}