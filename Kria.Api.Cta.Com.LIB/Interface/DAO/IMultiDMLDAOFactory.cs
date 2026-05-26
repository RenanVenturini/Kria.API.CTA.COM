using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Kria.Api.Cta.Com.LIB.Interface.DAO;

public interface IMultiDMLDAOFactory
{
    IMultiDMLDAO<T> Criar<T>(string providerName, string connectionString);
}
