using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Net;
using System.Net.Mail;
using Core.Dominio;
using Tareo.Aplicacion.SCode.IServicios;
using Tareo.Dominio.Entidades;
using System.Configuration;
using System.Net.Mime;
using Tareo.Dominio.Entidades.SCode.EntidadesReporte;
using System.Drawing;
using System.Drawing.Printing;
using System.Xml.Linq;
using System.Security.Policy;

namespace Tareo.Aplicacion.SCode.Servicios
{
    public class TemplateHtmlEmail 
    {
        public static string GetHtmlEmail(Item objSession)
        {
            string html = "";
            string url = ConfigurationManager.AppSettings["UrlBaseServer"] + "/Home/Authentication?key=" + objSession.Id;
            html = $@"<!DOCTYPE html>
                        <html>
                        <head>
	                        <title>Inicio de sesión</title>
	                        <style type='text/css'>
		                        body {{
			                        margin: 0;
			                        padding: 0;
			                        font-family: Arial, sans-serif;
		                        }}

		                        .container {{
			                        width: 100%;
			                        max-width: 600px;
			                        margin: 0 auto;
			                        padding: 20px;
			                        box-sizing: border-box;
			                        text-align: center;
		                        }}

		                        h1 {{
			                        font-size: 24px;
			                        margin-bottom: 20px;
		                        }}

		                        p {{
			                        margin-bottom: 10px;
			                        line-height: 1.5;
                                    text-align: center;
		                        }}

		                       .container a {{
			                        display: inline-block;
			                        background-color: #4CAF50;
			                        color: #fff;
			                        padding: 10px 20px;
			                        border: none;
			                        border-radius: 4px;
			                        font-size: 16px;
			                        cursor: pointer;
			                        margin-top: 20px;
                                    text-decoration: none;
                                    color: white !important;
		                        }}
	                        </style>
                        </head>
                        <body>
	                        <div class='container'>
		                        <h1>Inicio de sesión</h1>
		                        <p>Hola {objSession.nombre},</p>
		                        <p>Te informamos que se ha iniciado sesión en tu cuenta el {objSession.descripcion}. Sólo puedes iniciar sesión en tu cuenta a través del siguiente enlace generado por el sistema ,no compartas este enlace con nadie.</p>
                                <p>Si no has sido tú, te recomendamos que cambies tu contraseña inmediatamente.</p>       
		                        <a href='{url}' target='_blank' >Ir a mi cuenta</a>
	                        </div>
                        </body>
                        </html>";

            return html;
        }
    }
}
