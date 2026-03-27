using System;

namespace Tareo.Aplicacion.Dto
{
    public class UsuarioDto
    {
        public string Id { get; set; }
        public string Username { get; set; }
        public string NombreCompleto { get; set; }
        public string Roles { get; set; }
        public bool Activo { get; set; }
        // Nota: Nunca enviar el PasswordHash al cliente
    }

    public class LoginRequestDto
    {
        public string Username { get; set; }
        public string Password { get; set; }
    }

    public class AuthResponseDto
    {
        public string Token { get; set; }
        public string Username { get; set; }
        public string NombreCompleto { get; set; }
        public string Roles { get; set; }
    }
}
