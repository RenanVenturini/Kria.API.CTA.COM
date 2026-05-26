using Kria.Api.Cta.Com.LIB.Entidades;

namespace Kria.Api.Cta.Com.LIB.Interface.DAO;

public interface ITauxRodoviasDao
{
    public TAuxRodovias ObterNumeroDaRodovia(string siglaRodovia);
    public TAuxRodovias ObterCodRodoviaCentralizado(int codRodovia, float kmInicial);
}