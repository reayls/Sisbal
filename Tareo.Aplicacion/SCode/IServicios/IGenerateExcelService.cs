using Core.Dominio;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Tareo.Aplicacion.Dto;
using Tareo.Dominio.Entidades;
using Tareo.Dominio.Entidades.SCode.EntidadesReporte;

namespace Tareo.Aplicacion.SCode.IServicios
{
    public interface IGenerateExcelService : IService<Item>
    {
        byte[] GenerateExcelReporte(IEnumerable<Item> lista);

    }
}
