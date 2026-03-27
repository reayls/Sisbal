using Core.Dominio.Entidades;
using System;

namespace Tareo.Dominio.Entidades
{
    public class Persona : Entity
    {
        public string Dni { get; set; }
        public string NombreCompleto { get; set; }
        public DateTime FechaNacimiento { get; set; }
        public byte[] RowVersion { get; set; }
    }
}
