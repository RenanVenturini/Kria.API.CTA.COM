using Kria.Api.Cta.Com.LIB.Entidades;
using Kria.Api.Cta.Com.LIB.Interface.DAO;
using Kria.Lib.BancoDeDados.Entidades;
using Kria.Lib.BancoDeDados.Interfaces;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.Extensions.DependencyInjection;

namespace Kria.Api.Cta.Com.LIB.DAO;

public class TsysCodigosDao : ITsysCodigosDao
{
    private readonly IBancoDeDados _bancoDeDados;
    readonly string _nomeTabela = nameof(TsysCodigos);

    public TsysCodigosDao(IServiceProvider serviceProvider)
    {
        using var scope = serviceProvider.CreateScope();
        var dBContext = scope.ServiceProvider.GetService<IDbContext>();
        _bancoDeDados = dBContext!.ObterConexaoBd();
    }

    public int ObterUltimoId(string codigo)
    {
        try
        {
            string query = $"SELECT ProxCod FROM {_nomeTabela} WHERE Codigo = '{codigo}' ";
            var maxId = _bancoDeDados.ObterUnicoValor(query.ToString());

            if (string.IsNullOrEmpty(maxId?.ToString())) maxId = 0;

            return Convert.ToInt32(maxId);
        }
        catch (Exception)
        {
            return 0;
        }
    }

    public int AtualizarUltimoId(int id, string codigo)
    {
        try
        {
            int registroAtualizado = 0;

            string query = $"Update {_nomeTabela} SET ProxCod = ?ProxCod WHERE Codigo = ?Codigo ";

            List<ParametroBD> parametros = new List<ParametroBD>
            {
                new ParametroBD("?ProxCod", id),
                new ParametroBD("?Codigo", codigo)
            };

            registroAtualizado = _bancoDeDados.Atualizar(query, parametros);
            if (registroAtualizado != 0) return id;
            
            return registroAtualizado;
        }
        catch (Exception)
        {
            throw new Exception("Erro ao atualizar o id da syscodigo");
        }
    }
}