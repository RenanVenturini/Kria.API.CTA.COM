using Kria.Api.Cta.Com.LIB.Entidades;
using Kria.Api.Cta.Com.LIB.Interface.DAO;
using Kria.Api.Cta.Com.LIB.Interface.BLL;
using Kria.Lib.BancoDeDados.Interfaces;
using Microsoft.Extensions.DependencyInjection;

namespace Kria.Api.Cta.Com.LIB.DAO;

public class TabProcRelDao : ITabProcRelDao
{
    private readonly IBancoDeDados _bancoDeDados;
    private readonly IDMLDAO<TabProcRel>? _tabProcRel;
    private readonly IDMLDAO<TabProcRelAb>? _tabProcRelAb;
    
    public TabProcRelDao(IServiceProvider serviceProvider, 
        ITsysCodigosDao tsysCodigosDao,
        IDMLDAO<TabProcRel> tabProcessosAb,
        IDMLDAO<TabProcRelAb> tabProcRelAb
        )
    {
        using var scope = serviceProvider.CreateScope();
        var dBContext = scope.ServiceProvider.GetService<IDbContext>();
        _bancoDeDados = dBContext!.ObterConexaoBd();
        _tabProcRel = tabProcessosAb;
        _tabProcRelAb = tabProcRelAb;
    }
    
    public TabProcRel InserirProcRel(TabProcRel tabProcRel) => _tabProcRel?.Inserir(tabProcRel) ?? new TabProcRel();

    public TabProcRelAb InserirProcRelAb(TabProcRel tabProcRel)
    {
        var tabProcRelAb = TabProcRel.GerarAb(tabProcRel);
        return _tabProcRelAb?.Inserir(tabProcRelAb) ?? new TabProcRelAb();
    }
}