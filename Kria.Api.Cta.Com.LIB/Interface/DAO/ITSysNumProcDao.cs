namespace Kria.Api.Cta.Com.LIB.Interface.DAO;

public interface ITSysNumProcDao
{
    public int ObterUltimoId();
    public int AtualizarUltimoId(int novoId);
    public void InserirAnoNovoSeNaoExistir();
}