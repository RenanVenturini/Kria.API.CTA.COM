using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Kria.Api.Cta.Com.LIB
{
    public class TAuxTiposOcorrencias
    {
        public int CodTipoOcorrencia { get; set; }
        public string? TipoOcorrencia { get; set; }
        public string? DescrOcorrencia { get; set; }
        public int? CodClasseOcorrencia { get; set; }
        public int? Prioridade { get; set; }
        public int? Forma { get; set; }
        public int? GerarConservacao { get; set; }
        public int? RegAcidente { get; set; }
        public int? RegCongest { get; set; }
        public int? RegAnimais { get; set; }
        public int? RegVitimas { get; set; }
        public int? RegVitimasFatais { get; set; }
        public int? RegVitimasFeridas { get; set; }
        public int? RegVitimasFeridasOuFatais { get; set; }
        public int? VerificaVitimas { get; set; }
        public int? VerificaVeiculos { get; set; }
        public int? VerificaProvidencias { get; set; }
        public int? VerificaTempos { get; set; }
        public int? VerificaAnimais { get; set; }
        public int? VerificaAcidentes { get; set; }
        public int? VerificaRecursos { get; set; }
        public int? RelGrupo { get; set; }
        public string? RelClass { get; set; }
        public int? ModoSelRelatTurno { get; set; }
        public string? GrupoRelatTurno { get; set; }
        public int? OrdemRelatTurno { get; set; }
        public int? ModoMensagem { get; set; }
        public decimal? TempoMaxAtendOcorrencia { get; set; }
        public decimal? TempoMaxChLocOcorrencia { get; set; }
        public string? CodExport { get; set; }
        public int? CodProtocolo { get; set; }
        public int? Ativo { get; set; }
        public int? VerificaEixosSuspensos { get; set; }
        public int? RegIncidente { get; set; }
        public int? RegDanos { get; set; }
        public int? RegAtropelamento { get; set; }
        public int? RegPane { get; set; }
        public int? RegMedico { get; set; }
        public int? RegCargaExc { get; set; }
        public int? VerificaFotos { get; set; }
        public string? GruposMensagem { get; set; }
        public string? XmlConf { get; set; }
        public int? Tablet { get; set; }
        public string? CodApp { get; set; }
        public int? IdTipoWaze { get; set; }
        public int? VerifInterd { get; set; }
        public int? RegInterd { get; set; }
        public int? RegObra { get; set; }
        public int? RegClima { get; set; }
        public int? RegCroqui { get; set; }
        public int? VerificaCpf { get; set; }
        public int? VerificaBo { get; set; }
        public int? RegCargas { get; set; }
        public int? RegIncendio { get; set; }
        public int? RegComboio { get; set; }
        public int? RegEnvolvidos { get; set; }
        public int? MaxEnvolvidos { get; set; }
        public int? MinEnvolvidos { get; set; }
        public string? EnvolvidosPermitidos { get; set; }
    }
}
