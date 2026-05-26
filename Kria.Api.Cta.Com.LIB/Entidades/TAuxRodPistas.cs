using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Kria.Api.Cta.Com.LIB.Entidades
{
    public class TAuxRodPistas
    {
        public int CodRodPista { get; set; }
        public string? RodPista { get; set; }
        public int CodRodovia { get; set; }

        public int TemSentAsc { get; set; }
        public int TemSentDesc { get; set; }

        public decimal? KmPistaIni { get; set; }
        public decimal? KmPistaFim { get; set; }

        public int? TipoPista { get; set; }
        public string? TipoCirculacao { get; set; }
        public bool Principal { get; set; }

        public int CodArea { get; set; }
        public string? CodAreaAsc { get; set; }
        public string? CodAreaDesc { get; set; }
    }
}
