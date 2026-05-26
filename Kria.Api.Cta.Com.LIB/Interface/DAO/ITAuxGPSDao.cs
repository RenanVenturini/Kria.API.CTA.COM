using Kria.Api.Cta.Com.LIB.Entidades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Kria.Api.Cta.Com.LIB.Entidades.Dto;

namespace Kria.Api.Cta.Com.LIB.Interface.DAO;

public interface ITAuxGpsDao
{
    public TAuxGPS ObterConcessionaria(int codRodovia, int codSentido, int km, float latitude, float longitude);
    public List<TauxMapemanetoGpsDto> ObterPossicaoGpsRodovia();
}
