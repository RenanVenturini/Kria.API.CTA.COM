using Kria.Api.Cta.Com.LIB.Entidades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Kria.Api.Cta.Com.LIB.Ultils.Banco
{
    public static class MontarStringConnection
    {
        public static string Connection(TAuxConcessionarias concessionarias)
        {
            string dataSource = string.Empty;
            string dbDataSource = concessionarias.BDDataSource ?? string.Empty;

            if (dbDataSource.Contains(@"\\"))
            {
                var separadoSource = dbDataSource.Split(@"\\");
                dataSource = @$"{separadoSource[0]}\{separadoSource[1]}";
            }
            else
            {
                dataSource = concessionarias.BDDataSource ?? string.Empty;
            }

            return $"{dataSource};User Id={concessionarias.BDUser};Password={concessionarias.BDPwd};";
        }
    }
}
