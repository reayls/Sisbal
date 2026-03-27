namespace Tareo.Dominio.Entidades
{
    using Core.Dominio.Entidades;
    using System;

    public class UbicacionMaterial : Entity
    {
        public Guid UbicacionBalanzaId { get; set; }
        public Guid MaterialId { get; set; }
        public bool Visible { get; set; } = true;
        public int Orden { get; set; }
        public string ModosPermitidos { get; set; }
        public string ColorAcento { get; set; }
        public string Descripcion { get; set; }

        // Navegacion
        public UbicacionBalanza UbicacionBalanza { get; set; }
        public Material Material { get; set; }
        public ICollection<PantallaModo> PantallasModo { get; set; }
    }
}
