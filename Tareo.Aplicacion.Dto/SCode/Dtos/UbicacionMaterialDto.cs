namespace Tareo.Aplicacion.Dto
{
    using System;

    public class UbicacionMaterialDto : AbstractDto
    {
        public string UbicacionBalanzaId { get; set; }
        public string MaterialId { get; set; }
        public bool Visible { get; set; }
        public int Orden { get; set; }
        public string ModosPermitidos { get; set; }
        public string ColorAcento { get; set; }
        public string Descripcion { get; set; }

        // Campos de visualizacion
        public string NombreMaterial { get; set; }
        public string NombreUbicacion { get; set; }
        public string CodigoMaterial { get; set; }
        public string IconoMaterial { get; set; }
    }
}
