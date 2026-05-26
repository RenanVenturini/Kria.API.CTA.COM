using Kria.Api.Cta.Com.LIB.Entidades;
using Kria.Api.Cta.Com.LIB.Interface.DAO;
using Kria.Lib.BancoDeDados.Entidades;
using Kria.Lib.BancoDeDados.Interfaces;
using Microsoft.Extensions.DependencyInjection;

namespace Kria.Api.Cta.Com.LIB.DAO;

public class TAuxDetalhamentoDao : ITAuxDetalhamentoDao
{
    private readonly IBancoDeDados _bancoDeDados;
    private readonly string _nomeTabela = nameof(TAuxDetalhamento);
    
    public TAuxDetalhamentoDao(IServiceProvider serviceProvider)
    {
        using var scope = serviceProvider.CreateScope();
        var dBContext = scope.ServiceProvider.GetService<IDbContext>();
        _bancoDeDados = dBContext!.ObterConexaoBd();
    }
    
    public TAuxDetalhamento ObterCodigoDetalheProcesso(int? tipoProcesso, int? codigoDetalhe)
    {
        try
        {
            string query = $"SELECT * FROM {_nomeTabela} WHERE CodTipoProcesso = ?CodTipoProcesso and CodDetalhe = ?CodDetalhe ";

            List<ParametroBD> parametros = new List<ParametroBD>()
            {
                new ParametroBD("?CodTipoProcesso", tipoProcesso!),
                new ParametroBD("?CodDetalhe", codigoDetalhe!)
            };
            
            var auxDetalhamento = _bancoDeDados.ObterListaTipada<TAuxDetalhamento>(query, parametros).FirstOrDefault();
            return auxDetalhamento ?? new TAuxDetalhamento();
        }
        catch (Exception ex)
        {
            throw new Exception("Erro ao Obter Codigo Detalhe Processo: ");
        }
    }
}