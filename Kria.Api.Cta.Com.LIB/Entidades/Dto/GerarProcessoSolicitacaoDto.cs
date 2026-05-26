using Kria.Api.Cta.Com.LIB.Ultils.Appsettings;

namespace Kria.Api.Cta.Com.LIB.Entidades.Dto;

public class GerarProcessoSolicitacaoDto
{
    public static TabProcessosAb GerarProcesso(Solicitacao solicitacao)
    {
        return new TabProcessosAb()
        {
            DataInicio = DateTime.Now,
            UserIns = PegarAppSettingsConfig.Obter("Processo", "UsuarioInsersao"),
            DataIns = DateTime.Now,
            UsuarioID = solicitacao.Nome ?? string.Empty,
            ObsFormaContato = solicitacao.Email ?? string.Empty,
            TelefoneID = string.Empty,
            dddID = string.Empty,
            DadosCondutor = solicitacao.Nome ?? string.Empty,
            DataOcorrenciaUsr = DateTime.Now,
            NumOcorrencia = 0,
            DataOcorrencia = DateTime.Now,
            Observacao = solicitacao.Descricao ?? string.Empty,
            CodTipoProcesso = int.TryParse(solicitacao.CodTipoProcesso, out var tipoProcesso) ? tipoProcesso : null!,
            CodDetalhe = int.TryParse(solicitacao.CodDetalhe, out var codigoDetalhe) ? codigoDetalhe : null!,
            DocOrigem = solicitacao.OrigemDocumento ?? null!,
            PlacaVeiculo = solicitacao.Placa ?? null!,
            NumLigacoes = 0,
        };
    }
}