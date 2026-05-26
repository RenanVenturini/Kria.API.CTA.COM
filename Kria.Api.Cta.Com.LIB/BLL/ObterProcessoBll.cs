using Kria.Api.Cta.Com.LIB.DAO;
using Kria.Api.Cta.Com.LIB.Entidades;
using Kria.Api.Cta.Com.LIB.Interface.BLL;
using Kria.Api.Cta.Com.LIB.Interface.DAO;
using Kria.Api.Cta.Com.LIB.Ultils.Banco;

namespace Kria.Api.Cta.Com.LIB.BLL;

public class ObterProcessoBll(ITabProcessosDao tabProcessosDao, ITAuxConcessionariasDao tAuxConcessionariasDao, IDapper dapperExcutar) : IObterBll
{ 
    public RespConsultaProceso ConsultaProceso(int numeroProcesso)
    {
        // Resposta padrão (quando não encontrar nada “decisivo”)
        static RespConsultaProceso DefaultResponse() => new RespConsultaProceso
        {
            Estado = "En Análisis",
            SubEstado = "",
            Descripcion = "La solicitud está en análisis",
            FechaEvento = ""
        };

        var respConsulta = DefaultResponse();

        // Guard clauses / validações iniciais
        if (numeroProcesso <= 0)
            return null;

        var concessionaria = tAuxConcessionariasDao.Obter();
        if (concessionaria == null)
          return respConsulta;

        var connectionString = MontarStringConnection.Connection(concessionaria);
        var tipoBanco = Banco.ObterTipoDeBanco(concessionaria.BDType);

        var retornoProcesso = tabProcessosDao.ConsultarSolicitacao(
            numeroProcesso, tipoBanco, connectionString);

        if (retornoProcesso == null || retornoProcesso.Processo == "Processo não encontrado")
        {
            return null;
        }

        // Consulta de eventos (ordem de prioridade):
        // 1) tipo=1 status=""  -> Finalizado/Procede
        // 2) tipo=2 status=""  -> En Análisis/No Procede
        // 3) Qualquer coisa -> mantém padrão "en análisis"
        var tabProcEventos = new TabProcEventosDAO();
        var tiposEventos = new[] { 9, 16 };
        var statusEventos = new[] { "", "AB" }; // "" primeiro pois tem maior prioridade na sua regra

        foreach (var status in statusEventos)
        {
            foreach (var tipo in tiposEventos)
            {
                var eventos = tabProcEventos.ObterEvento(
                    numeroProcesso, tipo.ToString(), status);

                if (eventos == null)
                    continue;

                foreach (var evento in eventos)
                {
                    var complemento = evento?.Complemento ?? "";
                    DateTime dataEvento = evento?.DataEvento ?? DateTime.MinValue;
                    if (status == "")
                    {
                        if (tipo == 9)
                        {
                            // Decisão forte: Finalizado/Procede
                            return new RespConsultaProceso
                            {
                                Estado = "Finalizado",
                                SubEstado = "Procede",
                                Descripcion = complemento,
                                FechaEvento = dataEvento.ToString()                   

                            };
                        }
                        else // tipo == 2 (ou outros)
                        {
                            // Decisão: Finalizado / Não procede (complemento do evento)
                            return new RespConsultaProceso
                            {
                                Estado = "Finalizados",
                                SubEstado = "No Procede",
                                Descripcion = complemento,
                                FechaEvento = dataEvento.ToString()
                            };
                        }
                    }
                    else
                    {
                        return new RespConsultaProceso
                        {
                            Estado = "En Análisis",
                            SubEstado = "",
                            Descripcion = "La solicitud está en análisis",
                            FechaEvento = ""
                        };
                    }
                }
            }
        }
        // Se chegou aqui, nenhum evento “decisivo” foi encontrado.
        return respConsulta;
    }
}