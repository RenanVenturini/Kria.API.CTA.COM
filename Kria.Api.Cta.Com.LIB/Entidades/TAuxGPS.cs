using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Kria.Api.Cta.Com.LIB.Entidades
{
    public class TAuxGPS
    {
        public int CodRodovia { get; set; }
        public int CodSentido { get; set; }
        public int KM { get; set; }
        public int MT { get; set; }
        public float? Latitude { get; set; }
        public float? Longitude { get; set; }
        public float? Erro { get; set; }
        public float? Cerca { get; set; }
        public float? AngIni0 { get; set; }
        public int? AngFim0 { get; set; }
        public float? AngIni1 { get; set; }
        public int? AngFim1 { get; set; }
        public int? CodLocal { get; set; }
        public int? SelKM { get; set; }
        public int? CodConcessionaria { get; set; }
    }

}
