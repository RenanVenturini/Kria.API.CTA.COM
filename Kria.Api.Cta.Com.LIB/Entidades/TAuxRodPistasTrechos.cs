using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Kria.Api.Cta.Com.LIB.Entidades
{
    public class TAuxRodPistasTrechos
    {
        public int? CodRodPistaTrecho { get; set; }
        public int? CodRodPista { get; set; }
        public decimal? KmTrechoIni { get; set; }
        public decimal? KmTrechoFim { get; set; }
        public int? NumFaixasAsc { get; set; }
        public int? NumFaixasDesc { get; set; }
        public int? TipoLd { get; set; }
        public int? TipoLe { get; set; }
        public int? LarguraLd { get; set; }
        public int? LarguraLe { get; set; }
        public int? TipoPavimento { get; set; }
        public int? TipoTerreno { get; set; }
        public int? Reversivel { get; set; }
        public string? RefAsc { get; set; }
        public string? RefDesc { get; set; }
        public int? LarguraFaixa{ get; set; }
    }
}
