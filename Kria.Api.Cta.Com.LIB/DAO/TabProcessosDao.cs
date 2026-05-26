using System.Text;
using Kria.Api.Cta.Com.LIB.Dapper;
using Kria.Api.Cta.Com.LIB.Entidades;
using Kria.Api.Cta.Com.LIB.Enum;
using Kria.Api.Cta.Com.LIB.Interface.DAO;
using Kria.Lib.BancoDeDados.Entidades;
using Kria.Lib.BancoDeDados.Interfaces;
using Microsoft.Extensions.DependencyInjection;

namespace Kria.Api.Cta.Com.LIB.DAO;

public class TabProcessosDao : ITabProcessosDao
{
    private readonly IBancoDeDados _bancoDeDados;
    private readonly ITsysCodigosDao _tsysCodigosDao;
    private readonly IDMLDAO<TabProcessos>? _tabProcessos;
    private readonly IDMLDAO<TabProcessosAb>? _tabProcessosAb;

    public TabProcessosDao(IServiceProvider serviceProvider, ITsysCodigosDao tsysCodigosDao)
    {
        using var scope = serviceProvider.CreateScope();
        var dBContext = scope.ServiceProvider.GetService<IDbContext>();
        _bancoDeDados = dBContext!.ObterConexaoBd();
        _tsysCodigosDao = tsysCodigosDao;
        _tabProcessos = new DMLDAO<TabProcessos>(serviceProvider);
        _tabProcessosAb = new DMLDAO<TabProcessosAb>(serviceProvider);
    }
    
    public int ObterUltimoId() => _tsysCodigosDao.ObterUltimoId("processo");
    
    public TabProcessos InserirTabProcessos(TabProcessos tabProcessos) => _tabProcessos?.Inserir(tabProcessos) ?? new TabProcessos();

    public TabProcessosAb InserirTabProcessosAb(TabProcessos tabProcessos)
    {
        var tabProcessosAb = TabProcessos.CriarAb(tabProcessos);
        return _tabProcessosAb?.Inserir(tabProcessosAb) ?? new TabProcessosAb();
    }
    public int ObterNumLigacoes(int numProcesso, string procAb = "AB")
    {
        throw new NotImplementedException();
    }

    public bool VerificaProcesso(int numProcesso, string procAb)
    {
        throw new NotImplementedException();
    }

    public ConsultarSolicitacaoRetorno ConsultarSolicitacao(int numeroProcesso, EDBType typeBanco, string connectionString)
    {

        DapperExecutar dapperExecutar = new DapperExecutar();

        ConsultarSolicitacaoRetorno? resultado = dapperExecutar.Selecionar<ConsultarSolicitacaoRetorno>(
            @$"SELECT COALESCE(
                        MAX(CASE WHEN T.NUMPROCESSO IS NOT NULL THEN 'Processo Finalizado' END),
                        MAX(CASE WHEN TA.NUMPROCESSO IS NOT NULL THEN 'Processo em Andamento' END),
                        'Processo não encontrado'
                      ) AS Processo
                      FROM {typeof(TabProcessos).Name} T
                           FULL OUTER JOIN {typeof(TabProcessosAb).Name} TA ON T.NUMPROCESSO = TA.NUMPROCESSO
                      WHERE COALESCE(T.NUMPROCESSO, TA.NUMPROCESSO) = {numeroProcesso}",
            typeBanco,
            connectionString
        ).FirstOrDefault();

        return resultado ?? new ConsultarSolicitacaoRetorno();
    }

    public int AtualizaLigacoesTabProcessosAb(int numProcesso, int numLigacoes, string procAb = "AB")
    {
        throw new NotImplementedException();
    }
}