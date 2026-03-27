using System;

namespace Tareo.Aplicacion.Dto
{
    public class PesajeDto : AbstractDto
    {
        public int CodigoPesaje { get; set; }

        // FKs
        public string UbicacionBalanzaId { get; set; }
        public string MaterialId { get; set; }
        public string ConductorId { get; set; }
        public string VehiculoId { get; set; }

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

        // Estado
        public string EstadoPesaje { get; set; }

        // Recepción
        public string PesajeDespachoId { get; set; }
        public string QRCode { get; set; }
        public string GuiaRemision { get; set; }
        public string RUCRemitente { get; set; }
        public string RazonSocial { get; set; }

        // Vehículo auxiliar (opcional)
        public string PlacaCarreta { get; set; }

        // Ticket
        public int NumeroTicketImpreso { get; set; }

        // Campos de visualizacion (solo lectura, poblados por el backend)
        public string Placa { get; set; }
        public string DNI { get; set; }
        public string NombreConductor { get; set; }
    }
}
