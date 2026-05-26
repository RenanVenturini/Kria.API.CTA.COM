using System.Drawing;
using System.Runtime.InteropServices.ObjectiveC;
using System.Runtime.Intrinsics.X86;
using Kria.Api.Cta.Com.LIB.Entidades;

namespace Kria.Api.Cta.Com.LIB.BLL
{
    public class UtilBLL
    {
        public static string ObterDDD(string? NumTelefone)
        {
            try
            {
                if (string.IsNullOrEmpty(NumTelefone)) return null!;
                
                if (NumTelefone?.FirstOrDefault().ToString() != "0")
                {
                    var _ddd = NumTelefone?.Remove(2, NumTelefone.Length - 2);
                    return ValidarStringVazia(_ddd);
                }
                else
                {
                    var _ddd = NumTelefone?.Remove(3, NumTelefone.Length - 3).Remove(0, 1);
                    return ValidarStringVazia(_ddd);
                }
            }
            catch (Exception)
            {
                throw new Exception("TelComercial não pode ser vazio.");
            }
        }
        public static string? ObterDddTelefone(string? numTelefone)
        {
            try
            {
                if (string.IsNullOrEmpty(numTelefone)) return null;
                
                if (numTelefone?.FirstOrDefault().ToString() != "0")
                {
                    var ddd = numTelefone?.Remove(2, numTelefone.Length - 2);
                    return ValidarStringVazia(ddd);
                }
                else
                {
                    var ddd = numTelefone?.Remove(3, numTelefone.Length - 3).Remove(0, 1);
                    return ValidarStringVazia(ddd);
                }
            }
            catch (Exception)
            {
                return null;
            }
        }
        

        private static string ValidarStringVazia(string? valor)
        {
            if (!string.IsNullOrEmpty(valor))
                return valor;
            else
                return String.Empty;
        }

        public static string ObterTelefone(string? numTelefone)
        {
            if (string.IsNullOrEmpty(numTelefone)) return null!;
            
            if (numTelefone?.FirstOrDefault().ToString() != "0")
            {
                var telefone = numTelefone?.Remove(0, 2);
                return ValidarStringVazia(telefone).Trim();
            }
            else
            {
                var telefone = numTelefone?.Remove(0, 3);
                return ValidarStringVazia(telefone);
            }

        }

        public static string MontaObservacao(DadosProcesso? dadosProcesso)
        {
            string _observacao;

            //Descricao
            _observacao = $"Descrição: n/ {dadosProcesso?.Descricao} n/";
            //Cidade  //Estado
            _observacao += $"Cidade: {dadosProcesso?.Cidade} | Estado: {dadosProcesso?.Estado} n/";
            //Origem //Destino
            _observacao += $"Origem: {dadosProcesso?.Origem} | Destino: {dadosProcesso?.Destino} n/";
            //CPF-CNPJ
            _observacao += $"Documento: {dadosProcesso?.NumDocumento} n/";
            //CompartilharDados
            _observacao += $"Autoriza compartilhar dados: {dadosProcesso?.CompartilharDados} n/";

            return _observacao;
        }

        public static string ObterTelefoneFormatado(string? telefone)
        {
            if (telefone?.FirstOrDefault().ToString() != "0")
            {
                telefone = telefone?
                   .Replace("(", "")
                   .Replace(")", "")
                   .Replace("-", "")
                   .Replace(" ", "");

                return ValidarStringVazia(telefone);
            }

            return telefone;
        }
    }
}
