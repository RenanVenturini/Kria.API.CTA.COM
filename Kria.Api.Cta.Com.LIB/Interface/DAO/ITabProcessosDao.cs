using Kria.Api.Cta.Com.LIB.Entidades;
using Kria.Api.Cta.Com.LIB.Enum;

namespace Kria.Api.Cta.Com.LIB.Interface.DAO;

public interface ITabProcessosDao
{
    public int ObterUltimoId();
    public int ObterNumLigacoes(int numProcesso, string procAb = "AB");
    public bool VerificaProcesso(int numProcesso, string procAb);
    public ConsultarSolicitacaoRetorno ConsultarSolicitacao(int numeroProcesso, EDBType provider, string connectionString);
    public int AtualizaLigacoesTabProcessosAb(int numProcesso, int numLigacoes, string procAb = "AB");
    public TabProcessos InserirTabProcessos(TabProcessos tabProcessos);
    public TabProcessosAb InserirTabProcessosAb(TabProcessos tabProcessos);
}