namespace Tareo.Dominio.Entidades
{
    using Core.Dominio.Entidades;
    using System.Collections.Generic;

    public class Material : Entity
    {
        public string Codigo { get; set; }
        public string Nombre { get; set; }
        public string Descripcion { get; set; }
        public string Icono { get; set; }

        // Navegación
        public ICollection<UbicacionMaterial> UbicacionMateriales { get; set; }
        public ICollection<ConfiguracionMaterial> Configuraciones { get; set; }
        public ICollection<Pesaje> Pesajes { get; set; }
    }
}
