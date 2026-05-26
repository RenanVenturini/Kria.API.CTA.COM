using Kria.Api.Cta.Com.LIB.Entidades;

namespace Kria.Api.Cta.Com.LIB.Interface.DAO;

public interface ITabProcRelDao
{
    public TabProcRel InserirProcRel(TabProcRel tabProcRel);
    public TabProcRelAb InserirProcRelAb(TabProcRel tabProcRel);
}