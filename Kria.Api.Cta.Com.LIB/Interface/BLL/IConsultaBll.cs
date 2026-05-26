using Kria.Api.Cta.Com.LIB.Entidades;
using Kria.Api.Cta.Com.LIB.Entidades.Dto;

namespace Kria.Api.Cta.Com.LIB.Interface.BLL;

public interface IConsultaBll
{
    public ConsultarSolicitacaoRetorno ConsultarSolicitacao(int numeroProcesso);
     public InformacoesLocalizacaoDto ObterConcessionaria(double latitude, double longitude);
}