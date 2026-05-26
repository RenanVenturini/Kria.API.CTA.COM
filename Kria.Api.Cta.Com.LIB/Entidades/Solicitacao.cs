using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;
using Google.Protobuf.WellKnownTypes;

namespace Kria.Api.Cta.Com.LIB.Entidades
{
    public class Solicitacao
    {
        public string? Latitude { get; set; }
        public string? Longitude { get; set; }
        public string? Sentido { get; set; }
        public string? Local { get; set; }
        public string? TelResidencial { get; set; }
        public string? TelComercial { get; set; }
        public string? Celular { get; set; }
        public string? Nome { get; set; }
        public string? ClasseProcesso { get; set; }
        public string? CodTipoProcesso { get; set; }
        public string? CodDetalhe { get; set; }
        public string? Descricao { get; set; }
        public string? Logradouro { get; set; }
        public string? Numero { get; set; }
        public string? Complemento { get; set; }
        public string? CEP { get; set; }
        public string? Bairro { get; set; }
        public string? Cidade { get; set; }
        public string? Estado { get; set; }
        public string? Email { get; set; }
        public string? Sexo { get; set; }
        public string? Protocolo { get; set; }
        public string? TipoDocumento { get; set; }
        public string? NumDocumento { get; set; }
        public string? TmpFile { get; set; }
        public string? TmpFileName { get; set; }
        public string? Empresa { get; set; }
        public string? Estacao { get; set; }
        public string? Embarcacao { get; set; }
        public string? Linha { get; set; }
        public int? NumProcesso { get; set; }
        public DateTime? dataHora { get; set; }
        public string? OrigemDocumento { get; set; }
        public string? TipoVeiculo { get; set; }
        public string? Placa { get; set; }
        public string? Marca { get; set; }
        public string? Modelo { get; set; }
        public string? CorVeiculo { get; set; }
        public string? CidadeVeiculo { get; set; }
        public string? TipoOcorrencia { get; set; }
    }
}