using Kria.Api.Cta.Com.LIB.Entidades;

namespace Kria.Api.Cta.Com.LIB.Interface.DAO;

public interface ITAuxOrigemProcessosDao
{
    public TAuxOrigemProcessos ObterOrigemProcessos(string racaCor);
}