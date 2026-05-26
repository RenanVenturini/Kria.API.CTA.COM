using System.Diagnostics.CodeAnalysis;

namespace Kria.Api.Cta.Com.LIB.Entidades.Dto;

public class CriarUsuarioDao
{
    public static TabUsuarios Criar(Solicitud dados)
    {
        return new TabUsuarios
        {
            CodUsuario = int.MinValue,
            Tratamento = dados.Usuario?.Tratamiento,
            NomeUsuario = dados.Usuario?.Nombre,
            Email = dados.Correo,
            Sexo = dados.Usuario?.Sexo,
            Logradouro = dados.Usuario?.Calle,
            Numero = dados.Usuario?.NumeroResidencia,
            Complemento = dados.Usuario?.NumeroResidencia,
            Bairro = dados.Usuario?.Barrio,
            Cidade = dados.Usuario?.Ciudad,
            Uf = dados.Usuario?.SiglaEstado,
            Cep = dados.Usuario?.CodigoPostal,
            TipoTel0 = 2,
            Ddd0 = null,
            Tel0 = null,
            TipoTel1 = 1,
            Ddd1 = null,
            Tel1 = null,
            EnviarCorreio = 0,
            EnviarEmail = 0,
            Cpf = dados.Usuario?.Cpf,
            Rg = dados.Usuario?.DocumentoIdentidad,
            TipoPessoa = 0,
            Obs = null,
            Confidencial = 0,
            CodRacaCor = null
        };
    }
}