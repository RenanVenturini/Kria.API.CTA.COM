namespace Kria.Api.Cta.Com.LIB.Entidades.Dto;

public class GerarProcessoDados
{
    public static TabProcessosAb GerarProcesso(DadosProcesso dadosProcesso)
    {
        return new TabProcessosAb()
        {
            DataInicio = DateTime.Now,
            UserIns = "API/Site",
            DataIns = DateTime.Now,
            UsuarioID = dadosProcesso.Nome ?? string.Empty,
            ObsFormaContato = dadosProcesso.Email ?? string.Empty,
            TelefoneID = string.Empty,
            dddID = string.Empty,
            DadosCondutor = dadosProcesso.Nome ?? string.Empty,
            DataOcorrenciaUsr = DateTime.Now,
            CodRodovia = int.MinValue,
            NumOcorrencia = 0,
            DataOcorrencia = DateTime.Now,
            Observacao = dadosProcesso.Descricao ?? string.Empty,
            CodTipoProcesso = int.TryParse(dadosProcesso.CodTipoProcesso, out var tipoProcesso) ? tipoProcesso : null,
            CodDetalhe = int.TryParse(dadosProcesso.CodDetalhe, out var codigoDetalhe) ? codigoDetalhe : null,
            CorVeiculo = dadosProcesso.CorVeiculo ?? string.Empty,
            MarcaModelo = dadosProcesso.Marca + "/" + dadosProcesso.Modelo,
            PlacaVeiculo = dadosProcesso.Placa ?? string.Empty,
            AnoVeiculo = dadosProcesso.Ano,
            NumLigacoes = 0,
        };
    }
}