namespace Tareo.Aplicacion.Dto
{
    public class ConfiguracionSistemaDto : AbstractDto
    {
        public string Categoria { get; set; }
        public string Clave { get; set; }
        public string Valor { get; set; }
        public string Tipo { get; set; }
        public string Descripcion { get; set; }
    }
}
