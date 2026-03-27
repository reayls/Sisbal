namespace Tareo.Dominio.Entidades
{
    using Core.Dominio.Entidades;
    using System.Collections.Generic;

    public class Vehiculo : Entity
    {
        public string Placa { get; set; }
        public string PlacaCarreta { get; set; }
        public string Tipo { get; set; }
        public decimal? TaraReferencia { get; set; }
        public decimal? PesoBrutoMax { get; set; }

        // Navegación
        public ICollection<Pesaje> Pesajes { get; set; }
    }
}
