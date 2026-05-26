using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Kria.Api.Cta.Com.LIB.Entidades
{
    public class TAuxTiposVeiculos
    {
        public int CodTipoVeiculo { get; set; }
        public string? TipoVeiculo { get; set; }
        public string? Resicon { get; set; }
        public int? VeiculoCodigo { get; set; }
        public int? CodExport { get; set; }
        public int? TranspCarga { get; set; }
        public int? TranspPassageiros { get; set; }
        public int? SolicitaCinto { get; set; }
        public int? SolicitaCapacete { get; set; }
        public string? ClassTipoServico { get; set; }
        public string? ClassPotencia { get; set; }
        public string? GrupoVeic { get; set; }
        public int? Ativo { get; set; }
        public int? VerificarEixos { get; set; }
        public decimal? NumEixosPadrao { get; set; }
    }
}
