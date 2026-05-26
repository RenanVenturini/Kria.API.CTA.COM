namespace Kria.Api.Cta.Com.LIB.Interface.DAO;

public interface ITsysCodigosDao
{
    public int ObterUltimoId(string codigo);
    public int AtualizarUltimoId(int id, string descricaoCodigo);
}