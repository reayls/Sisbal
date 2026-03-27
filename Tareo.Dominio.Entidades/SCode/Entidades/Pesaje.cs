namespace Tareo.Dominio.Entidades
{
    using Core.Dominio.Entidades;
    using System;

    public class Pesaje : Entity
    {
        // Código auto-incremental
        public int CodigoPesaje { get; set; }

        // FKs
        public Guid UbicacionBalanzaId { get; set; }
        public Guid MaterialId { get; set; }
        public Guid? ConductorId { get; set; }
        public Guid? VehiculoId { get; set; }

        // Operación
        public string Modo { get; set; }
        public string TipoPesaje { get; set; }

        // Pesos
        public decimal? Peso1 { get; set; }
        public long? FechaPeso1 { get; set; }
        public string UsuarioPeso1 { get; set; }

        public decimal? Peso2 { get; set; }
        public long? FechaPeso2 { get; set; }
        public string UsuarioPeso2 { get; set; }

        public decimal? PesoNeto { get; set; }

        // Estado de negocio (no confundir con ESTADO de Entity = soft delete)
        public string EstadoPesaje { get; set; } = "PENDIENTE";

        // Recepción
        public Guid? PesajeDespachoId { get; set; }
        public string QRCode { get; set; }
        public string GuiaRemision { get; set; }
        public string RUCRemitente { get; set; }
        public string RazonSocial { get; set; }

        // opcional
        public string PlacaCarreta { get; set; }

        // Ticket
        public int NumeroTicketImpreso { get; set; } = 0;

        // Navegación
        public UbicacionBalanza UbicacionBalanza { get; set; }
        public Material Material { get; set; }
        public Conductor Conductor { get; set; }
        public Vehiculo Vehiculo { get; set; }
        public Pesaje PesajeDespacho { get; set; }
    }
}
