using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Kria.Api.Cta.Com.LIB.Entidades
{
    public class TabUsuariosKCOM
    {
        public int CodUsuario { get; set; }
        public int? TipoPessoa { get; set; }
        public string Tratamento { get; set; } = string.Empty;
        public string NomeUsuario { get; set; } = string.Empty;
        public int? Confidencial { get; set; }
        public int? DocIdCodTipo { get; set; }
        public string DocIdNumero { get; set; } = string.Empty;
        public string DocIdOrgaoEmissor { get; set; } = string.Empty;
        public DateTime? DocIdDataEmissao { get; set; }
        public DateTime? DocIdDataValidade { get; set; }
        public double? Idade { get; set; }
        public int? NivelInstrucao { get; set; }
        public string Sexo { get; set; } = string.Empty;
        public int? CodNecessidade { get; set; }
        public int? EstadoCivil { get; set; }
        public DateTime? DataNasc { get; set; }
        public string Nacionalidade { get; set; } = string.Empty;
        public string Naturalidade { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string Cpf { get; set; } = string.Empty;
        public string NomePai { get; set; } = string.Empty;
        public string NomeMae { get; set; } = string.Empty;
        public string EndResTipoLogradouro { get; set; } = string.Empty;
        public string EndResLogradouro { get; set; } = string.Empty;
        public string EndResComplemento { get; set; } = string.Empty;
        public string EndResNumero { get; set; } = string.Empty;
        public int? EndResCep { get; set; }
        public string EndResUf { get; set; } = string.Empty;
        public string EndResCidade { get; set; } = string.Empty;
        public string EndResBairro { get; set; } = string.Empty;
        public string EndComTipoLogradouro { get; set; } = string.Empty;
        public string EndComLogradouro { get; set; } = string.Empty;
        public string EndComComplemento { get; set; } = string.Empty;
        public string EndComNumero { get; set; } = string.Empty;
        public int? EndComCep { get; set; }
        public string EndComUf { get; set; } = string.Empty;
        public string EndComCidade { get; set; } = string.Empty;
        public string EndComBairro { get; set; } = string.Empty;
        public int? TelTipo1 { get; set; }
        public string TelDdd1 { get; set; } = string.Empty;
        public string TelNum1 { get; set; } = string.Empty;
        public int? TelTipo2 { get; set; }
        public string TelDdd2 { get; set; } = string.Empty;
        public string TelNum2 { get; set; } = string.Empty;
        public string Ocupacao { get; set; } = string.Empty;
        public string LocalTrabalho { get; set; } = string.Empty;
        public string ObsUsuario { get; set; } = string.Empty;
        public DateTime? DataIns { get; set; }
        public string UserIns { get; set; } = string.Empty;
        public DateTime? DataMod { get; set; }
        public string UserMod { get; set; } = string.Empty;
    }

}
