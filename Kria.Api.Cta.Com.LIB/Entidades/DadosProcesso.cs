using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Kria.Api.Cta.Com.LIB.Entidades.Dto;

namespace Kria.Api.Cta.Com.LIB.Entidades
{
    public class DadosProcesso
    {
        public string? Nome { get; set; }
        public string? Email { get; set; }
        public string? Telefone { get; set; }
        public string? Cidade { get; set; }
        public string? Bairro { get; set; }
        public string? Estado { get; set; }
        public string? Proprietario { get; set; }
        public string? NumDocumento { get; set; }
        public string? NomeCondutor { get; set; }
        public string? Marca { get; set; }
        public string? Modelo { get; set; }
        public string? CorVeiculo { get; set; }
        public int? Ano { get; set; }
        public string? Placa { get; set; }
        public DateTime Data { get; set; }
        public DateTime? Hora { get; set; }
        public string? Rodovia { get; set; }
        public string? Origem { get; set; }
        public string? Destino { get; set; }
        public int KM { get; set; }
        public string? Descricao { get; set; }
        public int? NumOcorrencia { get; set; }
        public DateTime? DataOcorrencia { get; set; }
        public bool? CompartilharDados { get; set; }
        public string? CodTipoProcesso { get; set; }
        public string? CodDetalhe { get; set; }
        public int? NumProcesso { get; set; }
        
        public TabUsuarioDto? Usuario { get; set; }
    }
}
