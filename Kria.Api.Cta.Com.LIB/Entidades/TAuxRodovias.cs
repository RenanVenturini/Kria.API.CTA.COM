using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Kria.Api.Cta.Com.LIB.Entidades
{
    public class TAuxRodovias
    {
        public int CodRodovia { get; set; }
        public string? SiglaRodovia { get; set; }
        public string? NomeRodovia { get; set; }
        public float? KMInicial { get; set; }
        public float? KMFinal { get; set; }
        public int? SentidosPermitidos { get; set; }
        public string? DigRodovia { get; set; }
        public string? CodExport { get; set; }
        public int? CodConcessionaria { get; set; }
        public int? CodSentAsc { get; set; }
        public int? CodSentDesc { get; set; }
        public short? InvKM { get; set; }
        public short? InvPT { get; set; }
        public short? ForaDoTrecho { get; set; }
        public string Cor { get; set; } = string.Empty;
    }
}
