using Core.Dominio;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Tareo.Dominio.Entidades;

namespace Tareo.Aplicacion.SCode.IServicios
{
    public interface ISendEmailService : IService<Item>
    {
        void SendEmailPrincipal(Item data);
    }
}
