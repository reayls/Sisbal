using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using System;
using System.Collections.Generic;
using System.IdentityModel.Tokens.Jwt;
using System.Linq;
using System.Security.Claims;
using System.Text;
using Tareo.Aplicacion.Dto;
using Tareo.Dominio.Entidades;
using Microsoft.AspNetCore.Authorization;
using Core.Dominio;

namespace Web.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly IConfiguration _configuration;
        private readonly IService<Usuario> ServiceUsuario;

        public AuthController(IConfiguration configuration, IService<Usuario> serviceUsuario)
        {
            _configuration = configuration;
            this.ServiceUsuario = serviceUsuario ?? throw new ArgumentNullException(nameof(serviceUsuario));
        }

        [AllowAnonymous]
        [HttpPost("login")]
        public IActionResult Login([FromBody] LoginRequestDto request)
        {
            // 1. Buscar al usuario en la BD         
            // En un entorno real se debe comparar el hash de la contraseña, ejemplo con BCrypt: 
            // BCrypt.Net.BCrypt.Verify(request.Password, usuario.PasswordHash)
            // Aquí compararemos directamente para la implementación inicial.
            
            var usuario = ServiceUsuario.Find(u => u.Username == request.Username && u.PasswordHash == request.Password && u.Activo);

            if (usuario == null)
            {
                return Unauthorized(new { message = "Usuario o contraseña incorrectos" });
            }

            // 2. Generar JWT Token
            var jwtSettings = _configuration.GetSection("JwtSettings");
            var key = Encoding.ASCII.GetBytes(jwtSettings.GetValue<string>("Secret"));
            var claims = new List<Claim>
            {
                new Claim(ClaimTypes.NameIdentifier, usuario.Id.ToString()),
                new Claim(ClaimTypes.Name, usuario.Username),
                new Claim("NombreCompleto", usuario.NombreCompleto ?? string.Empty)
            };

            if (!string.IsNullOrEmpty(usuario.Roles))
            {
                var roles = usuario.Roles.Split(',');
                foreach (var role in roles)
                {
                    claims.Add(new Claim(ClaimTypes.Role, role.Trim()));
                }
            }

            var tokenDescriptor = new SecurityTokenDescriptor
            {
                Subject = new ClaimsIdentity(claims),
                Expires = DateTime.UtcNow.AddMinutes(jwtSettings.GetValue<int>("ExpirationInMinutes")),
                Issuer = jwtSettings.GetValue<string>("Issuer"),
                Audience = jwtSettings.GetValue<string>("Audience"),
                SigningCredentials = new SigningCredentials(new SymmetricSecurityKey(key), SecurityAlgorithms.HmacSha256Signature)
            };

            var tokenHandler = new JwtSecurityTokenHandler();
            var token = tokenHandler.CreateToken(tokenDescriptor);
            var tokenString = tokenHandler.WriteToken(token);

            // 3. Devolver la respuesta
            return Ok(new AuthResponseDto
            {
                Token = tokenString,
                Username = usuario.Username,
                NombreCompleto = usuario.NombreCompleto,
                Roles = usuario.Roles
            });
        }
    }
}
