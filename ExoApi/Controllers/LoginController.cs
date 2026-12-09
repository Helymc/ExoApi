using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using ExoApi.Interfaces;
using ExoApi.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;

namespace ExoApi.Controllers
{
    /// <summary>
    /// Autenticação: gera o token JWT usado nas rotas protegidas.
    /// </summary>
    [Route("api/[controller]")]
    [ApiController]
    [Produces("application/json")]
    public class LoginController : ControllerBase
    {
        private readonly IUsuarioRepository _usuarioRepository;
        private readonly IConfiguration _config;

        public LoginController(IUsuarioRepository usuarioRepository, IConfiguration config)
        {
            _usuarioRepository = usuarioRepository;
            _config = config;
        }

        /// <summary>
        /// Faz login e retorna um token JWT.
        /// </summary>
        /// <remarks>
        /// Exemplo:
        ///
        ///     POST /api/Login
        ///     { "email": "admin@exoapi.com", "senha": "admin123" }
        /// </remarks>
        /// <response code="200">Login realizado; retorna o token.</response>
        /// <response code="400">Dados de login ausentes ou inválidos.</response>
        /// <response code="401">E-mail ou senha incorretos.</response>
        [HttpPost]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ErroResponse), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ErroResponse), StatusCodes.Status401Unauthorized)]
        public IActionResult Login([FromBody] LoginViewModel login)
        {
            var usuario = _usuarioRepository.Login(login.Email, login.Senha);

            if (usuario == null)
            {
                return Unauthorized(new ErroResponse
                {
                    Status = 401,
                    Mensagem = "E-mail ou senha inválidos."
                });
            }

            var claims = new[]
            {
                new Claim(JwtRegisteredClaimNames.Sub, usuario.Id.ToString()),
                new Claim(JwtRegisteredClaimNames.Email, usuario.Email),
                new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString()),
                new Claim(ClaimTypes.Role, usuario.Tipo)
            };

            var chave = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_config["Jwt:Key"]!));
            var credenciais = new SigningCredentials(chave, SecurityAlgorithms.HmacSha256);

            var token = new JwtSecurityToken(
                issuer: _config["Jwt:Issuer"],
                audience: _config["Jwt:Audience"],
                claims: claims,
                expires: DateTime.UtcNow.AddMinutes(60),
                signingCredentials: credenciais);

            return Ok(new
            {
                token = new JwtSecurityTokenHandler().WriteToken(token),
                expiraEm = token.ValidTo,
                tipo = usuario.Tipo
            });
        }
    }
}
