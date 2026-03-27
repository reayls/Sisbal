namespace Tareo.Dominio.Entidades
{
    using Core.Dominio.Entidades;
    using System;

    public class ConfiguracionMaterial : Entity
    {
        public Guid MaterialId { get; set; }
        public string Clave { get; set; }
        public string Valor { get; set; }
        public string Tipo { get; set; } = "string";
        public string Descripcion { get; set; }
        public string MensajeAlerta { get; set; }

        // Navegación
        public Material Material { get; set; }
    }
}
