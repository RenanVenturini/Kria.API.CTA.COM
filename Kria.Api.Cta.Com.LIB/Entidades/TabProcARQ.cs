using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Kria.Api.Cta.Com.LIB.Entidades
{
    public class TabProcARQ
    {
        public int? NumProcesso { get; set; }

        public int? NumARQ { get; set; }

        public string? ExtArq { get; set; }

        public string? Observacoes { get; set; }

        public byte[]? Arquivo { get; set; }

        public DateTime? DataArq { get; set; }

        public DateTime? DataIns { get; set; }

        public string? UserIns { get; set; }

        public DateTime? DataMod { get; set; }

        public string? UserMod { get; set; }
    }
}
