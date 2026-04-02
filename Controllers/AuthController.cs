using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using LocadoraMVC.Repository.Interfaces;
using LocadoraMVC.Models;

namespace LocadoraMVC.Controllers
{
    [Route("Auth")]
    public class AuthController : Controller  // Mudado de ControllerBase para Controller
    {
        public record LoginRequest(string UserName, string Password);
        private readonly IConfiguration _configuration;
        private readonly IRepository<Cliente> _clienteRepository;

        public AuthController(IConfiguration configuration, IRepository<Cliente> clienteRepository)
        {
            _configuration = configuration;
            _clienteRepository = clienteRepository;
        }

        [AllowAnonymous]
        [HttpGet("Login")]
        public IActionResult Login()
        {
            return View("~/Views/Auth/Login.cshtml", new LoginViewModel());
        }

        [AllowAnonymous]
        [HttpPost("Login")]
        [ValidateAntiForgeryToken]
        public IActionResult Login(LoginViewModel model)
        {
            if (!ModelState.IsValid)
                return View("~/Views/Auth/Login.cshtml", model);

            var cliente = ValidarCredenciais(model.Nome, model.Password);

            if (cliente == null)
            {
                model.ErrorMessage = "Credenciais Inválidas";
                return View("~/Views/Auth/Login.cshtml", model);
            }

            var token = GerarToken(cliente);

            Response.Cookies.Append("jwt_token", token, new CookieOptions
            {
                HttpOnly = true,
                Secure = false,
                SameSite = SameSiteMode.Strict,
                Expires = DateTimeOffset.UtcNow.AddMinutes(5)
            });

            return RedirectToAction("Index", "Home");
        }

        [HttpPost("Logout")]
        [ValidateAntiForgeryToken]
        public IActionResult Logout()
        {
            Response.Cookies.Delete("jwt_token");
            return RedirectToAction("Login");
        }

        [AllowAnonymous]
        [HttpPost("api/login")]
        public IActionResult LoginApi([FromBody] LoginRequest request)
        {
            var cliente = ValidarCredenciais(request.UserName, request.Password);

            if (cliente == null)
                return Unauthorized(new { Message = "Credenciais Invalidas" });

            var token = GerarToken(cliente);
            return Ok(new { token });
        }

        // ── Busca o cliente no banco e compara a senha ───────────────────────────
        private Cliente? ValidarCredenciais(string? userName, string? password)
        {
            if (string.IsNullOrWhiteSpace(userName) || string.IsNullOrWhiteSpace(password))
                return null;

            return _clienteRepository
                .BuscarTodos()
                .FirstOrDefault(c =>
                    string.Equals(c.Nome, userName, StringComparison.OrdinalIgnoreCase) &&
                    c.Password == password);
        }

        private string GerarToken(Cliente cliente)
        {
            var key = _configuration["Jwt:Key"]
                ?? throw new InvalidOperationException("Token invalido ou inexistente");

            var securityKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(key));
            var credentials = new SigningCredentials(securityKey, SecurityAlgorithms.HmacSha256);

            var claims = new[]
            {
            new Claim(JwtRegisteredClaimNames.Sub, cliente.Id.ToString()),
            new Claim(ClaimTypes.Name,             cliente.Nome ?? string.Empty),
            new Claim(ClaimTypes.Role,             cliente.Role ?? string.Empty),
            new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString())
        };

            var token = new JwtSecurityToken(
                issuer: _configuration["Jwt:Issuer"],
                audience: _configuration["Jwt:Audience"],
                claims: claims,
                expires: DateTime.UtcNow.AddHours(1),
                signingCredentials: credentials
            );

            return new JwtSecurityTokenHandler().WriteToken(token);
        }
    }
}