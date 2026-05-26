using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Kria.Api.Cta.Com.LIB.Entidades
{
    public class TabProcRel
    {
        public int? NumProcesso { get; set; }

        public short? TipoDocRel { get; set; }

        public int? NumDocRel { get; set; }

        public DateTime? DataDocRel { get; set; }

        public static TabProcRelAb GerarAb(TabProcRel tabProcRel)
        {
            return new TabProcRelAb()
            {
                NumProcesso = tabProcRel.NumProcesso,
                TipoDocRel = tabProcRel.TipoDocRel,
                NumDocRel = tabProcRel.NumDocRel,
                DataDocRel = tabProcRel.DataDocRel
            };
        }
    }
}
