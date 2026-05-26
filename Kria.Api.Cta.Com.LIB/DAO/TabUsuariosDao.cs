using Kria.Api.Cta.Com.LIB.Entidades;
using Kria.Api.Cta.Com.LIB.Interface.DAO;
using Kria.Lib.BancoDeDados.Entidades;
using Kria.Lib.BancoDeDados.Interfaces;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.Extensions.DependencyInjection;

namespace Kria.Api.Cta.Com.LIB.DAO;

public class TabUsuariosDao : ITabUsuariosDao
{
    private readonly IBancoDeDados _bancoDeDados;
    readonly string _nomeTabela = nameof(TabUsuarios);

    public TabUsuariosDao(IServiceProvider serviceProvider)
    {
        using var scope = serviceProvider.CreateScope();
        var dBContext = scope.ServiceProvider.GetService<IDbContext>();
        _bancoDeDados = dBContext!.ObterConexaoBd();
    }

    public int ObterUltimoId()
    {
        try
        {
            string query = $"SELECT MAX(CODUSUARIO) FROM {_nomeTabela}";
            var maxId = _bancoDeDados.ObterUnicoValor(query.ToString());

            if (string.IsNullOrEmpty(maxId?.ToString())) maxId = 0;

            return Convert.ToInt32(maxId);
        }
        catch (Exception)
        {
            return 0;
        }
    }
    
    public TabUsuarios Obter(string nome, string telefone)
    {
        try
        {
            string query = $"SELECT * FROM {_nomeTabela} WHERE NOMEUSUARIO = ?NOMEUSUARIO and TEL0 = ?TELEFONE";

            List<ParametroBD> parametros = new List<ParametroBD>()
            {
                new ParametroBD("?NOMEUSUARIO", nome),
                new ParametroBD("?TELEFONE", telefone),
            };
            
            var retorno = _bancoDeDados.ObterListaTipada<TabUsuarios>(query, parametros).FirstOrDefault();
            return retorno ?? new TabUsuarios();
        }
        catch (Exception ex)
        {
            throw new Exception("Erro ao Obter Codigo Raca Cor");
        }
    }
    
}