using System.IdentityModel.Tokens.Jwt;
using System.Linq;
using System.Security.Claims;
using System.Text;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;

namespace LocadoraMVC.Controllers
{
    
    public class Auth2Controller : ControllerBase
    {
        public record LoginRequest(string UserName, string Path, string Password);
        private readonly IConfiguration _configuration; //pega as configuracoes do appsetings.json

        public Auth2Controller(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        [HttpPost("login")]
        public IActionResult Login([FromBody] LoginRequest request)
        {
            string role = request.UserName.ToLower() switch
            {
                "admin" => "Admin",
                "client" => "Cliente",
                "dev" => "Desenvolvedor",
                _ => null //usuario invalido
            };

            if (role == null)
            {
                return Unauthorized(new { Message = "Credenciais Invalidas" });
            }

            //Criar Token
            var token = GerarToken(request.UserName, role);
            return Ok(new{token});
        }


        private string GerarToken(string userName, string role)
        {
            var key = _configuration["Jwt:Key"] ?? throw new InvalidOperationException("Token invalido ou inexistente"); //verifica se token existe
            var securityKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(key));
            var credentials = new SigningCredentials(securityKey, SecurityAlgorithms.Aes128CbcHmacSha256);  //criptografa as credenciais

            //Geracao do Token, enviar os Claims(Permissoes)
            var claims = new[]
            {
            new Claim(JwtRegisteredClaimNames.Sub, userName),
            new Claim(ClaimTypes.Name, userName),
            new Claim(ClaimTypes.Role, role),
            new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString())
        };
            var token = new JwtSecurityToken( //geracao do token
                issuer: _configuration["Jwt:Issuer"],
                audience: _configuration["Jwt:Audience"],
                claims: claims,
                expires: DateTime.Now.AddHours(1),
                signingCredentials: credentials
            );

            return new JwtSecurityTokenHandler().WriteToken(token); //PubliKey criptografada
        }
    }
}