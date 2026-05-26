using Kria.Api.Cta.Com.LIB.Entidades;

namespace Kria.Api.Cta.Com.LIB.Interface.BLL;

public interface ICadastrarProcessoBll
{
    public TabProcessosAb Inserir(Solicitacao solicitacao);
}