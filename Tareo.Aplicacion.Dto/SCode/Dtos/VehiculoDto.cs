namespace Tareo.Aplicacion.Dto
{
    public class VehiculoDto : AbstractDto
    {
        public string Placa { get; set; }
        public string PlacaCarreta { get; set; }
        public string Tipo { get; set; }
        public decimal? TaraReferencia { get; set; }
        public decimal? PesoBrutoMax { get; set; }
    }
}
