using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Kria.Api.Cta.Com.LIB.Entidades.Dto
{
    public class PistaSentidoRodovia
    {
        public int CodRodPista { get; set; }
        public string RodPista { get; set; }
        public int CodRodovia { get; set; }
        public int TemSentAsc { get; set; }
        public int TemSentDesc { get; set; }
        public decimal? KmPistaIni { get; set; }
        public decimal? KmPistaFim { get; set; }
        public string? RefAsc { get; set; }
        public string? RefDesc { get; set; }
    }
}
