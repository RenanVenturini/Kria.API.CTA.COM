using Kria.Api.Cta.Com.LIB.Entidades;
using Kria.Api.Cta.Com.LIB.Interface.DAO;
using Kria.Lib.BancoDeDados.Entidades;
using Kria.Lib.BancoDeDados.Interfaces;
using Microsoft.Extensions.DependencyInjection;

namespace Kria.Api.Cta.Com.LIB.DAO;

public class LogDao : ILogDao
{
    IBancoDeDados _bancoDeDados;
    private readonly IDMLDAO<TabProcessosCom>? _dmldao;
    private readonly IDMLDAO<TabProcessosComLog>? _dmldaoLog;
    readonly string _nomeTabela = nameof(TabProcessosCom);

    public LogDao(IServiceProvider serviceProvider)
    {
        using var scope = serviceProvider.CreateScope();
        var dBContext = scope.ServiceProvider.GetService<IDbContext>();
        _bancoDeDados = dBContext!.ObterConexaoBd();
        _dmldao = new DMLDAO<TabProcessosCom>(serviceProvider);
    }

    public bool InserirLog(string mensagem, string status, string retorno, int codConcessionaria, int statusAlertaMsg, string userIns, int numProcesso)
    {
        TabProcessosCom log = new(mensagem, status, retorno, codConcessionaria, statusAlertaMsg, userIns, numProcesso);

        TabProcessosComLog comLog = new(codConcessionaria, statusAlertaMsg, userIns, numProcesso, status, retorno);

        if (status.Contains("ConsultarConcessionaria::Mapeamento"))
            return true;
        
        if (codConcessionaria > 0)
            _dmldao?.Inserir(log);

        if (retorno == "500")
            _dmldaoLog?.Inserir(comLog);

        return _dmldao!.ComandoExecutadoComSucesso;
    }
}