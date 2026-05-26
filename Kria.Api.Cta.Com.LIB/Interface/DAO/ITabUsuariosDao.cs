using Kria.Api.Cta.Com.LIB.Entidades;

namespace Kria.Api.Cta.Com.LIB.Interface.DAO;

public interface ITabUsuariosDao
{
    public int ObterUltimoId();
    public TabUsuarios Obter(string nome, string telefone);
}