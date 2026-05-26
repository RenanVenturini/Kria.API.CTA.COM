using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Kria.Api.Cta.Com.LIB.Entidades
{
    public class TAuxLocais
    {
        public int CodLocal { get; set; }
        public string? LocalRodovia { get; set; }
        public int? RelGrupo { get; set; }
        public string? RelClass { get; set; }
        public int? CodExport { get; set; }
        public int? LocalPadrao { get; set; }
        public string? ClassLocal { get; set; }
        public int? Ativo { get; set; }
        public string? IdLocal { get; set; }
        public int? PracaPedagio { get; set; }
    }
}
