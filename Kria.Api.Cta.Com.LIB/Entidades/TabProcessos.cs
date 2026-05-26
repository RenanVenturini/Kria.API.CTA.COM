using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Kria.Api.Cta.Com.LIB.Entidades
{
    public class TabProcessos
    {
        public int NumProcesso { get; set; }

        public DateTime? DataInicio { get; set; }

        public DateTime? DataFim { get; set; }

        public int? CodSituacaoProc { get; set; }

        public int? NumLigacoes { get; set; }

        public int? CodOrigemProc { get; set; }

        public string? DocOrigem { get; set; }

        public int? NumControle { get; set; }

        public string? dddID { get; set; }

        public string? TelefoneID { get; set; }

        public string? UsuarioID { get; set; }

        public int? CodTipoProcesso { get; set; }

        public int? CodDetalhe { get; set; }

        public int? CodUsuario { get; set; }

        public string? Observacao { get; set; }

        public int? CodResp { get; set; }

        public short? ModoResp { get; set; }

        public int? CodRodPista { get; set; }

        public int? CodRodovia { get; set; }

        public int? CodRede { get; set; }

        public int? KM { get; set; }

        public int? KMComp { get; set; }

        public int? CodSentido { get; set; }

        public int? CodLocal { get; set; }

        public int? CodTipoOcorrencia { get; set; }

        public int? CodPracaPedagio { get; set; }

        public string? PlacaVeiculo { get; set; }

        public string? MarcaModelo { get; set; }

        public int? AnoVeiculo { get; set; }

        public string? CidadeVeiculo { get; set; }

        public string? CorVeiculo { get; set; }

        public string? DadosCondutor { get; set; }

        public int? CodTipoVeiculo { get; set; }

        public int? NumOcorrencia { get; set; }

        public DateTime? DataOcorrencia { get; set; }

        public DateTime? DataNaoLocalizado { get; set; }

        public int? NumOcorrenciaNaoLoc { get; set; }

        public DateTime? DataOcorrenciaNaoLoc { get; set; }

        public DateTime? DataLocalizado { get; set; }

        public DateTime? DataConclusao { get; set; }

        public double? TempoMaxConc { get; set; }

        public DateTime? DataOcorrenciaUsr { get; set; }

        public string? IDAtendente { get; set; }

        public int? CodAreaResp { get; set; }

        public int? CodResultProc { get; set; }

        public string? Protocolo { get; set; }

        public int? CodConcessionaria { get; set; }

        public int? CodFormaContato { get; set; }

        public string? ObsFormaContato { get; set; }

        public short? TipoTelId { get; set; }

        public int? NumCE { get; set; }

        public short? PlacaCadastrada { get; set; }

        public int? CodAcaoCadastro { get; set; }

        public string? infoCadastro { get; set; }

        public string? Ramal { get; set; }

        public short? KMFim { get; set; }

        public short? KMCompFim { get; set; }

        public int? CodTipoSolucao { get; set; }

        public string? DescrSolucao { get; set; }

        public int? CodPontoRefIni { get; set; }

        public int? CodPontoRefFim { get; set; }

        public string? UserIns { get; set; }

        public DateTime? DataIns { get; set; }

        public string? UserMod { get; set; }

        public DateTime? DataMod { get; set; }

        public string? UserEnc { get; set; }

        public DateTime? DataEnc { get; set; }

        public int? CodPrioridade { get; set; }

        public double? ValorRecarga { get; set; }

        public string? MarcoKM { get; set; }

        public int? CODPRACAPEDAGIOVIA { get; set; }

        public int? CODFORMAPGTO { get; set; }

        public int? CODBANCOPGTO { get; set; }

        public static TabProcessosAb CriarAb(TabProcessos tabProcessos)
        {
            return new TabProcessosAb()
            {
                NumProcesso = tabProcessos.NumProcesso,
                DataInicio = tabProcessos.DataInicio,
                DataFim = tabProcessos.DataFim,
                CodSituacaoProc = tabProcessos.CodSituacaoProc,
                NumLigacoes = tabProcessos.NumLigacoes,
                CodOrigemProc = tabProcessos.CodOrigemProc,
                DocOrigem = tabProcessos.DocOrigem ?? string.Empty,
                NumControle = tabProcessos.NumControle,
                dddID = tabProcessos.dddID ?? string.Empty,
                TelefoneID = tabProcessos.TelefoneID ?? string.Empty,
                UsuarioID = tabProcessos.UsuarioID ?? string.Empty,
                CodTipoProcesso = tabProcessos.CodTipoProcesso,
                CodDetalhe = tabProcessos.CodDetalhe,
                CodUsuario = tabProcessos.CodUsuario,
                Observacao = tabProcessos.Observacao ?? string.Empty,
                CodResp = tabProcessos.CodResp,
                ModoResp = tabProcessos.ModoResp,
                CodRodPista = tabProcessos.CodRodPista,
                CodRodovia = tabProcessos.CodRodovia,
                CodRede = tabProcessos.CodRede,
                KM = tabProcessos.KM,
                KMComp = tabProcessos.KMComp,
                CodSentido = tabProcessos.CodSentido,
                CodLocal = tabProcessos.CodLocal,
                CodTipoOcorrencia = tabProcessos.CodTipoOcorrencia,
                CodPracaPedagio = tabProcessos.CodPracaPedagio,
                PlacaVeiculo = tabProcessos.PlacaVeiculo ?? string.Empty,
                MarcaModelo = tabProcessos.MarcaModelo ?? string.Empty,
                AnoVeiculo = tabProcessos.AnoVeiculo,
                CidadeVeiculo = tabProcessos.CidadeVeiculo ?? string.Empty,
                CorVeiculo = tabProcessos.CorVeiculo ?? string.Empty,
                DadosCondutor = tabProcessos.DadosCondutor ?? string.Empty,
                CodTipoVeiculo = tabProcessos.CodTipoVeiculo,
                NumOcorrencia = tabProcessos.NumOcorrencia,
                DataOcorrencia = tabProcessos.DataOcorrencia,
                DataNaoLocalizado = tabProcessos.DataNaoLocalizado,
                NumOcorrenciaNaoLoc = tabProcessos.NumOcorrenciaNaoLoc,
                DataOcorrenciaNaoLoc = tabProcessos.DataOcorrenciaNaoLoc,
                DataLocalizado = tabProcessos.DataLocalizado,
                DataConclusao = tabProcessos.DataConclusao,
                TempoMaxConc = tabProcessos.TempoMaxConc,
                DataOcorrenciaUsr = tabProcessos.DataOcorrenciaUsr,
                IDAtendente = tabProcessos.IDAtendente ?? string.Empty,
                CodAreaResp = tabProcessos.CodAreaResp,
                CodResultProc = tabProcessos.CodResultProc,
                Protocolo = tabProcessos.Protocolo ?? string.Empty,
                CodConcessionaria = tabProcessos.CodConcessionaria,
                CodFormaContato = tabProcessos.CodFormaContato,
                ObsFormaContato = tabProcessos.ObsFormaContato ?? string.Empty,
                TipoTelId = tabProcessos.TipoTelId,
                NumCE = tabProcessos.NumCE,
                PlacaCadastrada = tabProcessos.PlacaCadastrada,
                CodAcaoCadastro = tabProcessos.CodAcaoCadastro,
                infoCadastro = tabProcessos.infoCadastro ?? string.Empty,
                Ramal = tabProcessos.Ramal ?? string.Empty,
                KMFim = tabProcessos.KMFim,
                KMCompFim = tabProcessos.KMCompFim,
                CodTipoSolucao = tabProcessos.CodTipoSolucao,
                DescrSolucao = tabProcessos.DescrSolucao ?? string.Empty,
                CodPontoRefIni = tabProcessos.CodPontoRefIni,
                CodPontoRefFim = tabProcessos.CodPontoRefFim,
                UserIns = tabProcessos.UserIns ?? string.Empty,
                DataIns = tabProcessos.DataIns,
                UserMod = tabProcessos.UserMod ?? string.Empty,
                DataMod = tabProcessos.DataMod,
                UserEnc = tabProcessos.UserEnc ?? string.Empty,
                DataEnc = tabProcessos.DataEnc,
                CodPrioridade = tabProcessos.CodPrioridade,
                ValorRecarga = tabProcessos.ValorRecarga,
                MarcoKM = tabProcessos.MarcoKM ?? string.Empty,
                CODPRACAPEDAGIOVIA = tabProcessos.CODPRACAPEDAGIOVIA,
                CODFORMAPGTO = tabProcessos.CODFORMAPGTO,
                CODBANCOPGTO = tabProcessos.CODBANCOPGTO,
            };
        }
    }
}