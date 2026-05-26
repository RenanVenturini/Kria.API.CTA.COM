using Kria.Api.Cta.Com.LIB.Entidades;

namespace Kria.Api.Cta.Com.LIB.Interface.DAO;

public interface ITAuxConcessionariasDao
{
    public TAuxConcessionarias Obter(int codConcessionaria);
    public TAuxConcessionarias Obter();
}