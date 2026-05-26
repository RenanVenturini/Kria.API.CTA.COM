using Kria.Api.Cta.Com.LIB.Ultils.Appsettings;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Kria.Api.Cta.Com.LIB.Entidades.Dto
{
    public class TabPABXProcessosDto
    {
        public static TabPABXProcessos GerarProcesso(Solicitacao solicitacao)
         => new()
         {
             NumProcesso = solicitacao.NumProcesso ?? 0,
             CodTipoProcesso = int.TryParse(solicitacao.CodTipoProcesso, out int tipoProcesso) ? tipoProcesso : null,
             CodDetalhe = int.TryParse(solicitacao.CodDetalhe, out int detalhe) ? detalhe : null,
             DataInicio = solicitacao.dataHora,
             DataFim = null,
             UsuarioID = null,
             TipoTelId = 0,
             DddID = null,
             TelefoneID = null,
             Ramal = null,
             PlacaVeiculo = solicitacao.Placa,
             MarcaModelo = solicitacao is { Marca: not null, Modelo: not null } ? $"{solicitacao.Marca}|{solicitacao.Modelo}" : "",
             CorVeiculo = solicitacao.CorVeiculo,
             Protocolo = null,
             CodConcessionaria = null,
             Observacao = solicitacao.Descricao,
             UserINS = null,
             DataINS = null,
             UserMod = null,
             DataMod = null,
             UserEnc = null,
             DataEnc = null,
         };
    }
}
