using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using Kria.Api.FaleConosco.Entidades;
using System.Security.Claims;
using System.Text;


namespace Kria.Api.Cta.Com.LIB.BLL
{
    public static class TokenBLL
    {
        public static string Secret = "ujrdf7d8863b48e547b9287d492b708e";

        public static string GerarToken(UsuarioToken login)
        {
            var tokenHandler = new JwtSecurityTokenHandler();
            var key = Encoding.ASCII.GetBytes(Secret);
            var tokenDescriptor = new SecurityTokenDescriptor
            {
                Subject = new ClaimsIdentity(new Claim[]
                {
                    new Claim(ClaimTypes.Name, login.Usuario.ToString()),
                    new Claim(ClaimTypes.Role, login.Role.ToString())
                }),
                Expires = DateTime.UtcNow.AddDays(5),
                SigningCredentials = new SigningCredentials(new SymmetricSecurityKey(key), SecurityAlgorithms.HmacSha256Signature)
            };
            var token = tokenHandler.CreateToken(tokenDescriptor);
            return tokenHandler.WriteToken(token);
        }

    }
}

