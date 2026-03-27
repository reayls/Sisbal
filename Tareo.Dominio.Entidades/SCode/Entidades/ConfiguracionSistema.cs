namespace Tareo.Dominio.Entidades
{
    using Core.Dominio.Entidades;

    public class ConfiguracionSistema : Entity
    {
        public string Categoria { get; set; }
        public string Clave { get; set; }
        public string Valor { get; set; }
        public string Tipo { get; set; } = "string";
        public string Descripcion { get; set; }
    }
}
