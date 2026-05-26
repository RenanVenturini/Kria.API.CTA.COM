using Kria.Api.Cta.Com.LIB.Entidades;
using Kria.Api.Cta.Com.LIB.Interface.BLL;
using Kria.Api.Cta.Com.LIB.Interface.DAO;

namespace Kria.Api.Cta.Com.LIB.BLL;

public class TabProcRelBll(ITabProcRelDao tabProcRelDao) : ITabProcRelBll
{
    public TabProcRelAb ProcRelAb(TabProcessosAb tabProcessosAb)
    {
        var tabProcRel = GerarTabProcRel(tabProcessosAb);
        return tabProcRelDao.InserirProcRelAb(tabProcRel);
    }
    
    public TabProcRel GerarTabProcRel(TabProcessosAb tabProcessosAb)
    {
        return new TabProcRel()
        {
            NumProcesso = tabProcessosAb.NumProcesso,
            TipoDocRel = 3,
            NumDocRel = tabProcessosAb.NumOcorrencia,
            DataDocRel = tabProcessosAb.DataOcorrencia
        };
    }
}