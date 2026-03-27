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
using System.Text.RegularExpressions;
using System.Data.SqlTypes;
using System.Xml.Linq;

namespace Tareo.Aplicacion.SCode.Servicios
{
    public class SendEmailService : ServiceAbstract<Item>, ISendEmailService
    {
        private readonly IRepository<Item> _repository_Item;
        public SendEmailService(IRepository<Item> repository_Item) : base(repository_Item)
        {
            _repository_Item = repository_Item;
        }

        public void SendEmailPrincipal(Item data)
        {
            string subject = "Solicitud de Inicio de Sesión";
            string displayname = "TAREO";
            string body = TemplateHtmlEmail.GetHtmlEmail(data);
            string to = "ealmanacins@gmail.com";
            string cc = ConfigurationManager.AppSettings["email_cc"];
            string bcc = ConfigurationManager.AppSettings["email_bcc"];

            EnviarEmail(to, cc, bcc, body, subject, displayname);
        }

        public static void EnviarEmail(string to, string cc, string bcc, string body, string subject, string displayname = "Tareo Service")
        {
            if (ConfigurationManager.AppSettings["EnableEmail"] != "true")
                return;

            var mailUserSp = ConfigurationManager.AppSettings["ServerUsuario"];

            if (mailUserSp == string.Empty)
                throw new Exception("Email por defecto para envio de correo invalido. /n comunicar al administrador (revisar Web.Config del sistema)");

            var mailSubject = subject;

            var mailMailBody = body;

            var mailPwdSp = ConfigurationManager.AppSettings["ServerPass"];

            var mailPort = ConfigurationManager.AppSettings["ServerPort"];

            var mailServerSp = ConfigurationManager.AppSettings["ServerHost"];

            var useDefaultCredentials = false;

            var EnableSsl = false;

            var msg = new MailMessage();

            var redirectEmail = ConfigurationManager.AppSettings["RedirectAllEmail"];
            if (redirectEmail != "")
            {
                foreach (var item in redirectEmail.Split(',').ToList())
                {
                    msg.To.Add(item);
                }
            }
            else
            {
                foreach (var item in to.Split(',').ToList())
                {
                    if (item != string.Empty && Regex.IsMatch(item, @"^[^@\s]+@[^@\s]+\.[^@\s]+$"))
                        msg.To.Add(item);
                }
            }
                  
            foreach (var item in cc.Split(',').ToList())
            {
                if (item != string.Empty && Regex.IsMatch(item, @"^[^@\s]+@[^@\s]+\.[^@\s]+$"))
                    msg.CC.Add(item);
            }

            foreach (var item in bcc.Split(',').ToList())
            {
                if (item != string.Empty && Regex.IsMatch(item, @"^[^@\s]+@[^@\s]+\.[^@\s]+$"))
                    msg.Bcc.Add(item);
            }

            if (String.IsNullOrEmpty(mailUserSp))
                return;

            msg.From = new MailAddress(mailUserSp, displayname, Encoding.UTF8);

            msg.Subject = mailSubject;

            msg.SubjectEncoding = Encoding.UTF8;

            msg.Body = mailMailBody;

            msg.BodyEncoding = Encoding.UTF8;

            msg.IsBodyHtml = true;

            msg.Priority = MailPriority.High;

            ContentType mimeType = new System.Net.Mime.ContentType("text/html");

            AlternateView alternate = AlternateView.CreateAlternateViewFromString(mailMailBody, new ContentType("text/html; charset=UTF-8"));

            msg.AlternateViews.Add(alternate);

            var client = new SmtpClient(mailServerSp, int.Parse(mailPort));

            if (useDefaultCredentials)
                client.UseDefaultCredentials = true;
            else
                client.Credentials = new NetworkCredential(mailUserSp, mailPwdSp);

            client.EnableSsl = EnableSsl;
            client.DeliveryMethod = SmtpDeliveryMethod.Network;

            try
            {
                ServicePointManager.ServerCertificateValidationCallback =
                    (s, certificate, chain, sslPolicyErrors) => true;
                client.Send(msg);
            }

            catch (Exception ex)
            {
                throw ex;
            }
        }
    }
}
