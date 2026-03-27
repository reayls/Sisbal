using AutoMapper;
using Tareo.Aplicacion.Dto;
using Tareo.Dominio.Entidades;

namespace Web.Mapeadores
{
    public class MapperProfileConfig : Profile
    {
        public MapperProfileConfig()
        {
            // Conversores Globales para compatibilidad del Frontend (Hex a Byte[])
            CreateMap<string, byte[]>().ConvertUsing(s => HexStringToBytes(s));
            CreateMap<byte[], string>().ConvertUsing(s => BytesToHexString(s));

            // Mapeo Bidireccional
            CreateMap<Item, ItemDto>().ReverseMap();
            CreateMap<Persona, PersonaDto>().ReverseMap();

            // Mapeos SISBAL
            CreateMap<UbicacionBalanza, UbicacionBalanzaDto>().ReverseMap();
            CreateMap<Material, MaterialDto>().ReverseMap();
            CreateMap<Conductor, ConductorDto>().ReverseMap();
            CreateMap<Vehiculo, VehiculoDto>().ReverseMap();
            CreateMap<ConfiguracionMaterial, ConfiguracionMaterialDto>().ReverseMap();
            CreateMap<ConfiguracionSistema, ConfiguracionSistemaDto>().ReverseMap();
            CreateMap<Usuario, UsuarioDto>().ReverseMap();
            CreateMap<UbicacionMaterial, UbicacionMaterialDto>()
                .ForMember(d => d.NombreMaterial, opt => opt.MapFrom(s => s.Material != null ? s.Material.Nombre : null))
                .ForMember(d => d.NombreUbicacion, opt => opt.MapFrom(s => s.UbicacionBalanza != null ? s.UbicacionBalanza.Nombre : null))
                .ForMember(d => d.CodigoMaterial, opt => opt.MapFrom(s => s.Material != null ? s.Material.Codigo : null))
                .ForMember(d => d.IconoMaterial, opt => opt.MapFrom(s => s.Material != null ? s.Material.Icono : null));

            CreateMap<UbicacionMaterialDto, UbicacionMaterial>()
                .ForMember(d => d.UbicacionBalanza, opt => opt.Ignore())
                .ForMember(d => d.Material, opt => opt.Ignore())
                .ForMember(d => d.PantallasModo, opt => opt.Ignore());
            CreateMap<PantallaModo, PantallaModoDto>()
                .ForMember(d => d.NombreMaterial, opt => opt.MapFrom(s => s.UbicacionMaterial != null && s.UbicacionMaterial.Material != null ? s.UbicacionMaterial.Material.Nombre : null))
                .ForMember(d => d.NombreUbicacion, opt => opt.MapFrom(s => s.UbicacionMaterial != null && s.UbicacionMaterial.UbicacionBalanza != null ? s.UbicacionMaterial.UbicacionBalanza.Nombre : null));
            CreateMap<PantallaModoDto, PantallaModo>()
                .ForMember(d => d.UbicacionMaterial, opt => opt.Ignore());
            CreateMap<Pesaje, PesajeDto>()
                .ForMember(d => d.Placa, opt => opt.MapFrom(s => s.Vehiculo != null ? s.Vehiculo.Placa : null))
                .ForMember(d => d.DNI, opt => opt.MapFrom(s => s.Conductor != null ? s.Conductor.DNI : null))
                .ForMember(d => d.NombreConductor, opt => opt.MapFrom(s => s.Conductor != null ? s.Conductor.Nombre : null));
            CreateMap<PesajeDto, Pesaje>()
                .ForMember(d => d.Conductor, opt => opt.Ignore())
                .ForMember(d => d.Vehiculo, opt => opt.Ignore())
                .ForMember(d => d.Material, opt => opt.Ignore())
                .ForMember(d => d.UbicacionBalanza, opt => opt.Ignore())
                .ForMember(d => d.PesajeDespacho, opt => opt.Ignore());
        }

        private byte[] HexStringToBytes(string s)
        {
            if (string.IsNullOrEmpty(s) || s == "000000000000") return new byte[8];
            int NumberChars = s.Length;
            byte[] bytes = new byte[NumberChars / 2];
            for (int i = 0; i < NumberChars; i += 2)
                bytes[i / 2] = System.Convert.ToByte(s.Substring(i, 2), 16);
            return bytes;
        }

        private string BytesToHexString(byte[] s)
        {
            if (s == null) return string.Empty;
            System.Text.StringBuilder hex = new System.Text.StringBuilder(s.Length * 2);
            foreach (byte b in s)
                hex.AppendFormat("{0:x2}", b);
            return hex.ToString();
        }
    }
}
