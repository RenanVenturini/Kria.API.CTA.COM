using Kria.Api.Cta.Com.LIB.DAO;
using Kria.Api.Cta.Com.LIB.Entidades;
using Kria.Api.Cta.Com.LIB.Entidades.Dto;
using Kria.Api.Cta.Com.LIB.Interface.BLL;
using Kria.Api.Cta.Com.LIB.Interface.DAO;
using Kria.Api.Cta.Com.LIB.Ultils.Banco;
using Microsoft.AspNetCore.Http.HttpResults;

namespace Kria.Api.Cta.Com.LIB.BLL;

public class ConsultarBll(ITabProcessosDao tabProcessosDao, IMapeamentoBll mapeamentoBll, ITAuxConcessionariasDao tAuxConcessionariasDao, IDapper dapperExcutar) : IConsultaBll
{
    public ConsultarSolicitacaoRetorno ConsultarSolicitacao(int numeroProcesso)
    {
        string numeroProcessoString = numeroProcesso.ToString().PadLeft(2, '0');
        string codigoConcessionaria = numeroProcessoString[^2..];

        if (!int.TryParse(codigoConcessionaria, out int codConcessionaria))
        {
            return new ConsultarSolicitacaoRetorno { Processo = "Código do processo inválido.", Concessionaria = "" };
        }

        var concessionaria = tAuxConcessionariasDao.Obter(codConcessionaria);
        if (concessionaria == null || concessionaria.BDType == null)
        {
            return new ConsultarSolicitacaoRetorno { Processo = "Processo não localizado.", Concessionaria = "Não foi possível localizar a concessionária que possui esse número de processo." };
        }

        var connectionString = MontarStringConnection.Connection(concessionaria);
        var tipoBanco = Banco.ObterTipoDeBanco(concessionaria.BDType);

        var retorno = tabProcessosDao.ConsultarSolicitacao(numeroProcesso, tipoBanco, connectionString);

        retorno.Concessionaria = retorno.Processo.Equals("Processo não encontrado", StringComparison.OrdinalIgnoreCase) ? "" : concessionaria.Concessionaria;

        return retorno;
    }

    public InformacoesLocalizacaoDto ObterConcessionaria(double latitude, double longitude) => mapeamentoBll.ObterInformacoesLocalizacao(latitude, longitude);
}