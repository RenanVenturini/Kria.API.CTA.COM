using Kria.Api.Cta.Com.LIB.Entidades;

namespace Kria.Api.Cta.Com.LIB.Interface.DAO;

public interface ITAuxRacaCorDao
{
    public int ObterUltimoId();
    public TAuxRacaCor InserirRacaCor(TAuxRacaCor auxRacaCor);
    public TAuxRacaCor ObterCorRaca(string racaCor);
}