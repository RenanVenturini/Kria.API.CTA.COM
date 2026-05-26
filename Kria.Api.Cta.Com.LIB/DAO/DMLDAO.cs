using System.Reflection;
using System.Text;
using Kria.Api.Cta.Com.LIB.Interface.DAO;
using Kria.Lib.BancoDeDados.Entidades;
using Kria.Lib.BancoDeDados.Interfaces;
using Microsoft.Extensions.DependencyInjection;

namespace Kria.Api.Cta.Com.LIB.DAO
{
    public class DMLDAO<T> : IDMLDAO<T>
    {
        public bool ComandoExecutadoComSucesso { get; private set; } = false;

        IBancoDeDados _bancoDeDados;

        public DMLDAO(IServiceProvider serviceProvider)
        {
            using var scope = serviceProvider.CreateScope();
            var dBContext = scope.ServiceProvider.GetService<IDbContext>();
            _bancoDeDados = dBContext!.ObterConexaoBd();
        }

        public int Atualizar(T registro, List<ParametroBD> parametros, List<string>? camposParaIgnorar = null)
        {
            try
            {
                int count = 1;
                string nomeTabela = registro!.GetType().Name;
                StringBuilder stbWhere = new StringBuilder();

                foreach (ParametroBD param in parametros)
                {
                    stbWhere.Append(string.Format(" {0} = {1} ", param.Nome!.Substring(1), param.Nome));
                    stbWhere.Append(count == parametros.Count ? "" : "AND");
                    count++;
                }

                var registrosAfetados = _bancoDeDados.AtualizarTipado(nomeTabela, stbWhere.ToString(), registro, camposParaIgnorar);
                ComandoExecutadoComSucesso = registrosAfetados > 0 ? true : false;
                return registrosAfetados;
            }
            catch (Exception ex)
            {
                ComandoExecutadoComSucesso = false;
                throw new Exception("Erro ao Atualizar Registro: " + ex.Message);
            }
        }
        public int Atualizar(string nomeTabela, T registro, List<ParametroBD> parametros, List<string>? camposParaIgnorar = null)
        {
            try
            {
                int count = 1;
                StringBuilder stbWhere = new StringBuilder();

                foreach (ParametroBD param in parametros)
                {
                    stbWhere.Append(string.Format(" {0} = {1} ", param.Nome!.Substring(1), param.Nome));
                    stbWhere.Append(count == parametros.Count ? "" : "AND");
                    count++;
                }

                var registrosAfetados = _bancoDeDados.AtualizarTipado(nomeTabela, stbWhere.ToString(), registro, camposParaIgnorar);
                ComandoExecutadoComSucesso = registrosAfetados > 0 ? true : false;
                return registrosAfetados;
            }
            catch (Exception ex)
            {
                ComandoExecutadoComSucesso = false;
                throw new Exception("Erro ao Atualizar Registro: " + ex.Message);
            }
        }


        public int Excluir(string nomeTabela, List<ParametroBD> parametros)
        {
            try
            {
                int count = 1;
                StringBuilder stbWhere = new StringBuilder();

                foreach (ParametroBD param in parametros)
                {
                    stbWhere.Append(string.Format(" {0} = {1} ", param.Nome!.Substring(1), param.Nome));
                    stbWhere.Append(count == parametros.Count ? "" : "AND");
                    count++;
                }

                string query = $"DELETE FROM {nomeTabela} WHERE {stbWhere}";

                var registrosAfetados = _bancoDeDados.Deletar(query, parametros);
                ComandoExecutadoComSucesso = registrosAfetados > 0 ? true : false;
                return registrosAfetados;
            }
            catch (Exception ex)
            {
                ComandoExecutadoComSucesso = false;
                throw new Exception("Erro ao Atualizar Registro: " + ex.Message);
            }
        }

        public int ExcluirPorQuery(string query, List<ParametroBD> parametros)
        {
            try
            {
                var registrosAfetados = _bancoDeDados.Deletar(query, parametros);
                ComandoExecutadoComSucesso = registrosAfetados > 0 ? true : false;
                return registrosAfetados;
            }
            catch (Exception ex)
            {
                ComandoExecutadoComSucesso = false;
                throw new Exception("Erro ao Atualizar Registro: " + ex.Message);
            }
        }

        public T Inserir(T registro, List<string>? camposParaIgnorar = null)
        {
            try
            {
                string nomeTabela = registro!.GetType().Name;

                var registrosAfetados = _bancoDeDados.InserirTipado(nomeTabela, registro, camposParaIgnorar);
                ComandoExecutadoComSucesso = registrosAfetados > 0 ? true : false;
                return registro;
            }
            catch (Exception ex)
            {
                ComandoExecutadoComSucesso = false;
                throw new Exception("Erro ao Inserir Registros: " + ex.Message);
            }

        }
        public int Inserir(string nomeTabela, T registro, List<string>? camposParaIgnorar = null)
        {
            try
            {
                var registrosAfetados = _bancoDeDados.InserirTipado(nomeTabela, registro, camposParaIgnorar);
                ComandoExecutadoComSucesso = registrosAfetados > 0 ? true : false;


                return registrosAfetados;
            }
            catch (Exception ex)
            {
                ComandoExecutadoComSucesso = false;
                throw new Exception("Erro ao Inserir Registros: " + ex.Message);
            }
        }

        public List<string> ObterListaDeCamposParaIgnorar(T registro, List<string>? listaDeCamposParaManter)
        {
            List<string> camposParaIgnorar = new();

            foreach (PropertyInfo propriedade in registro!.GetType().GetProperties())
            {
                string nomePropriedade = Convert.ToString(propriedade.Name);

                if (!listaDeCamposParaManter!.Contains(nomePropriedade))
                    camposParaIgnorar.Add(nomePropriedade);
            }

            return camposParaIgnorar;
        }
    }
}
