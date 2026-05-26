using Dapper;
using Kria.Api.Cta.Com.LIB.Enum;
using Kria.Api.Cta.Com.LIB.Interface.DAO;
using Kria.Api.Cta.Com.LIB.Ultils.Banco;
using System.Data;

namespace Kria.Api.Cta.Com.LIB.Dapper;

public class DapperExecutar : IDapper
{
    private IDbConnection CriarIntanciaBanco(EDBType tipo, string connectionString)
    {
        return tipo switch
        {
            EDBType.MSSqlServer => new System.Data.SqlClient.SqlConnection(connectionString),
            EDBType.Oracle => new Oracle.ManagedDataAccess.Client.OracleConnection(connectionString),
            _ => throw new NotSupportedException("Provider not supported")
        };

    }

    public int Atualizar(string query, EDBType tipo, string connectionString)
    {
        try
        {
            using var conn = CriarIntanciaBanco(tipo, connectionString);
            var linhasAfetadas = conn.Execute(query);
            return linhasAfetadas;
        }
        catch (Exception ex)
        {
            throw;
        }

    }

    public T AtualizarUnico<T>(T obj, string chavePrimaria, EDBType tipo, string connectionString)
    {
        try
        {
            using var conn = CriarIntanciaBanco(tipo, connectionString);

            var props = typeof(T)
                .GetProperties()
                .Where(p => p.GetValue(obj) != null)
                .ToList();

            if (!props.Any())
                throw new ArgumentException("O objeto não possui propriedades com valor para inserir.");

            var propId = props.FirstOrDefault(x => x.Name.Equals(chavePrimaria, StringComparison.OrdinalIgnoreCase));
            if (propId is null)
                throw new ArgumentException("O objeto precisa ter a chave primária preenchida para atualizar.");

            var propsUpdate = props.Where(x => !x.Name.Equals(chavePrimaria, StringComparison.OrdinalIgnoreCase)).ToList();

            if (!propsUpdate.Any())
                return default!;

            var sets = string.Join(", ", propsUpdate.Select(p => $"{p.Name.ToUpper()} = {Query.IdentificacaoParametro(tipo)}{p.Name}"));

            var sql = $"UPDATE {typeof(T).Name.ToUpper()} SET {sets} WHERE {chavePrimaria.ToUpper()} = {Query.IdentificacaoParametro(tipo)}{chavePrimaria}";
            return conn.QueryFirstOrDefault<T>(sql, obj) ?? default!;
        }
        catch (Exception ex)
        {
            return default!;
        }
    }

    public List<T> Selecionar<T>(string query, EDBType tipo, string connectionString)
    {
        try
        {
            using var conn = CriarIntanciaBanco(tipo, connectionString);
            var result = conn.Query<T>(query).ToList();
            return result;
        }
        catch (Exception ex)
        {
            throw;
        }
       
    }

    public dynamic SelecionarUnico(string query, EDBType tipo, string connectionString)
    {
        try
        {
            using var conn = CriarIntanciaBanco(tipo, connectionString);
            var result = conn.Query(query).ToList();
            return result;
        }
        catch (Exception ex)
        {
            throw;
        }

    }

    public int Inserir<T>(T obj, EDBType tipo, string connectionString)
    {
        try
        {
            using var conn = CriarIntanciaBanco(tipo, connectionString);

            var props = typeof(T)
                .GetProperties()
                .Where(p => p.GetValue(obj) != null)
                .ToList();

            if (!props.Any())
                throw new ArgumentException("O objeto não possui propriedades com valor para inserir.");

            var colunas = string.Join(", ", props.Select(p => p.Name.ToUpper()));
            var parametros = string.Join(", ", props.Select(p => Query.IdentificacaoParametro(tipo) + p.Name));

            var sql = $"INSERT INTO {typeof(T).Name.ToUpper()} ({colunas}) VALUES ({parametros})";

            return conn.Execute(sql, obj);
        }
        catch (Exception ex)
        {
            return 0;
        }
    }
}
