namespace Tareo.Dominio.Entidades
{
    using Core.Dominio.Entidades;
    using System.Collections.Generic;

    public class UbicacionBalanza : Entity
    {
        public string Codigo { get; set; }
        public string Nombre { get; set; }
        public string Ubicacion { get; set; }

        // Navegación
        public ICollection<UbicacionMaterial> UbicacionMateriales { get; set; }
        public ICollection<Pesaje> Pesajes { get; set; }
    }
}
