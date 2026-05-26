using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Kria.Api.Cta.Com.LIB.Entidades
{
    public class TAuxClassesProcessos
    {
        public int CodClasseProcesso { get; set; }
        public string ClasseProcesso { get; set; } = string.Empty;
        public string GrupoClasseProcesso { get; set; } = string.Empty;
        public int? Reclamacao { get; set; }
        public int? Informacao { get; set; }
        public int? Denuncia { get; set; }
        public int? Elogio { get; set; }
        public int? Solicitacao { get; set; }
        public int? Sugestao { get; set; }
        public int? Outros { get; set; }
        public int? Ressarcimento { get; set; }
    }
}
