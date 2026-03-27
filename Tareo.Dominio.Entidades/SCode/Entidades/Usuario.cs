namespace Tareo.Dominio.Entidades
{
    using System;
    using Core.Dominio.Entidades;

    public class Usuario : Entity
    {
        public string Username { get; set; }
        public string PasswordHash { get; set; }
        public string NombreCompleto { get; set; }
        public string Roles { get; set; } // Ejemplo: "Admin, Operador"
        public bool Activo { get; set; } = true;

    }
}
