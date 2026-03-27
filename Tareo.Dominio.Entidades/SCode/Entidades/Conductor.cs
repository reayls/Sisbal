namespace Tareo.Dominio.Entidades
{
    using Core.Dominio.Entidades;
    using System.Collections.Generic;

    public class Conductor : Entity
    {
        public string DNI { get; set; }
        public string Nombre { get; set; }
        public string Empresa { get; set; }
        public string Telefono { get; set; }

        // Navegación
        public ICollection<Pesaje> Pesajes { get; set; }
    }
}
