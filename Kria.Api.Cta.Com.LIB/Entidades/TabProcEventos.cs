using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Kria.Api.Cta.Com.LIB.Entidades
{
    public class TabProcEventos
    {
        public int NumProcesso { get; set; }
        public int NumEvento { get; set; }
        public DateTime? DataEvento { get; set; }
        public int? CodEvento { get; set; }
        public string Complemento { get; set; } = string.Empty;
        public int? ClassLig { get; set; }
        public string UserIns { get; set; } = string.Empty;
        public DateTime? DataIns { get; set; }
        public string UserMod { get; set; } = string.Empty;
        public DateTime? DataMod { get; set; }
        public int? Incicador { get; set; }
    }

}
