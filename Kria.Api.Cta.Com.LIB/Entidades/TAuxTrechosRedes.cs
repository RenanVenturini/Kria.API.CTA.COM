using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Kria.Api.Cta.Com.LIB.Entidades
{
    public class TAuxTrechosRedes
    {
        public int CodRodovia { get; set; }
        public decimal KmInicial { get; set; }
        public decimal? KmFinal { get; set; }
        public int? CodRede { get; set; }
    }
}
