using System;

namespace Tareo.Aplicacion.Dto
{
    public class PersonaDto : AbstractDto
    {
        public string Dni { get; set; }
        public string NombreCompleto { get; set; }
        public DateTime FechaNacimiento { get; set; }
    }
}
