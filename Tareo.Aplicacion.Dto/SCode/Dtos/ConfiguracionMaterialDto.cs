namespace Tareo.Aplicacion.Dto
{
    public class ConfiguracionMaterialDto : AbstractDto
    {
        public string MaterialId { get; set; }
        public string Clave { get; set; }
        public string Valor { get; set; }
        public string Tipo { get; set; }
        public string Descripcion { get; set; }
        public string MensajeAlerta { get; set; }
    }
}
