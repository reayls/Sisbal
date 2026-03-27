namespace Tareo.Aplicacion.Dto
{
    using System;

    public class PantallaModoDto : AbstractDto
    {
        public string UbicacionMaterialId { get; set; }

        // Identidad del modo
        public string Modo { get; set; }
        public int Orden { get; set; }

        // UI del boton de modo
        public string Label { get; set; }
        public string Sublabel { get; set; }
        public string Icono { get; set; }
        public string Color { get; set; }

        // Config de pesaje
        public string TipoPesaje { get; set; }
        public bool RequierePlaca { get; set; }
        public bool RequiereDNI { get; set; }
        public bool MostrarLED { get; set; }
        public int? NumeroPesaje { get; set; }
        public string Pesaje1Label { get; set; }
        public string Pesaje2Label { get; set; }

        // Config de recepcion
        public string MetodoRecepcion { get; set; }
        public bool MostrarNota { get; set; }
        public string Nota { get; set; }

        // UI de pantalla
        public string PaginaTitulo { get; set; }
        public string PaginaSubtitulo { get; set; }

        // Campos de visualizacion (readonly, desde navegacion)
        public string MaterialId { get; set; }
        public string NombreMaterial { get; set; }
        public string NombreUbicacion { get; set; }
        public string UbicacionBalanzaId { get; set; }
    }
}
