using Kria.Api.Cta.Com.LIB.Enum;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Kria.Api.Cta.Com.LIB.Interface.DAO;

public interface IDapper
{
    public int Inserir<T>(T obj, EDBType provider, string connectionString);
    public List<T> Selecionar<T>(string query, EDBType tipo, string connectionString);
    public dynamic SelecionarUnico(string query, EDBType tipo, string connectionString);
    public T AtualizarUnico<T>(T obj, string chavePrimaria, EDBType tipo, string connectionString);
    public int Atualizar(string query, EDBType tipo, string connectionString);

}
