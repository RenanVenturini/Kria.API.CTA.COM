using Kria.Api.Cta.Com.LIB.Entidades;

namespace Kria.Api.Cta.Com.LIB.Interface.DAO;

public interface ITAuxDetalhamentoDao
{
    public TAuxDetalhamento ObterCodigoDetalheProcesso(int? tipoProcesso, int? codDetalhe);
}