using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Net;
using System.Net.Mail;
using System.Text;
using System.Web;
using System.Web.Mvc;
using System.Web.Security;
using UnAplausoParaTi.Models;

namespace UnAplausoParaTi.Controllers
{
    public class HomeController : Controller
    {
        GTIRECONOCIMIENTOEntities db = new GTIRECONOCIMIENTOEntities();
        public ActionResult Index()
        {
            ViewBag.Mensaje = "";
            ViewBag.Error = "";
            var userAgent = Request.Headers["User-Agent"].ToString();
           
            if (IsMobileDevice(userAgent))
            {
                return View("Mobile");
            }
            else
            {
                return View("Index");

            }
        }

        private bool IsMobileDevice(string userAgent)
        {
            // Lista de patrones comunes de User-Agent de dispositivos móviles
            string[] mobileDevices = new string[]
            {
            "iphone", "ipad", "android", "blackberry", "windows phone", "opera mini", "iemobile"
            };

            userAgent = userAgent.ToLower();

            // Verificar si el User-Agent contiene uno de los dispositivos móviles
            return mobileDevices.Any(device => userAgent.Contains(device));
        }

        [HttpPost]
        public ActionResult Index(String username, String pass)
        { 

            int existe = db.USUARIOS.Where(i => i.USUARIO == username).Count();
            int existe2 = db.LISTAEMPLEADOS.Where(i => i.DOCUMENTO_IDENTIDAD == username).Count();
            var existe3 = db.USUARIOS.Where(i => i.USUARIO == username ).FirstOrDefault();
            if (db.USUARIOS.Where(i => i.USUARIO == username && i.PASSWORD == pass).Count() > 0)
            {
                USUARIOS u = db.USUARIOS.Where(i => i.USUARIO == username && i.PASSWORD == pass).First();


                //Session["Nombre"] = db.LISTAEMPLEADOS.Where(i => i.DOCUMENTO_IDENTIDAD == username).First().APELIIDOS_Y_NOMBRES; 
                //Session["Usuario"] = u.USUARIO; 
                //Session["Perfil"] = u.PERFIL;
                //Session["Mando"] = u.MANDO;

                FormsAuthenticationTicket ticket = new FormsAuthenticationTicket(1,
                                    username, //se guarda el username  
                                    DateTime.Now,
                                    DateTime.Now.AddMinutes(180),
                                    false,
                                    "", //se guarda datos adicionales en un string
                                    FormsAuthentication.FormsCookiePath);

                string encTicket = FormsAuthentication.Encrypt(ticket);
                Response.Cookies.Add(new HttpCookie(FormsAuthentication.FormsCookieName, encTicket));

                if (u.CAMBIARCLAVE == 1)
                {
                    return RedirectToAction("CompletarUsuario");
                }
                else
                { 
                    return RedirectToAction("Index", "Inicio", null);
                }
            }
            else if (existe == 0 && existe2 == 1)
            { 
                USUARIOS u = new USUARIOS();
                u.USUARIO = username;
                u.PASSWORD = username;
                u.ULTIMASESION = DateTime.Now;
                u.CAMBIARCLAVE = 1;
                u.PERFIL = 1;
                u.CORREO = "";
                u.SUPERIOR = "";
                u.MANDO = 0;
                try
                {
                    db.USUARIOS.Add(u);
                    db.SaveChanges();
                    Session["Usuario"] = u.USUARIO;
                    Session["Perfil"] = u.PERFIL;
                    Session["Nombre"] = db.LISTAEMPLEADOS.Where(i => i.DOCUMENTO_IDENTIDAD == username).First().APELIIDOS_Y_NOMBRES;
                    Session["Mando"] = u.MANDO;
                    if (u.CAMBIARCLAVE == 1)
                    {
                        FormsAuthenticationTicket ticket = new FormsAuthenticationTicket(1,
                                         username, //se guarda el username
                                         DateTime.Now,
                                         DateTime.Now.AddMinutes(180),
                                         false,
                                         "", //se guarda datos adicionales en un string
                                         FormsAuthentication.FormsCookiePath);

                        string encTicket = FormsAuthentication.Encrypt(ticket);
                        Response.Cookies.Add(new HttpCookie(FormsAuthentication.FormsCookieName, encTicket));

                        return RedirectToAction("CompletarUsuario");
                    }
                    else
                    {
                        return RedirectToAction("Index", "Inicio", null);
                    }
                }
                catch
                {

                }
            }
            else
            {
                ViewBag.Mensaje = "Usuario y/o clave incorrecta";
            }
             
            var userAgent = Request.Headers["User-Agent"].ToString();
            
            if (IsMobileDevice(userAgent))
            {
                return View("Mobile");
            }
            else
            {
                return View("Index"); 
            }


        }
        [Authorize]
        public ActionResult CompletarUsuario()
        {
          
            ViewBag.Nombre = User.Identity.Name;
           
            ViewBag.Mensaje = "";
            return View();
        }
        [HttpPost]
        public ActionResult CompletarUsuario(String pass, String repass, String email)
        {
            try
            {
                ViewBag.Nombre = User.Identity.Name;
            }
            catch
            {
                ViewBag.Nombre = "";
            }
            try
            {
                String usuario = User.Identity.Name;
                USUARIOS u = db.USUARIOS.Where(i => i.USUARIO.ToUpper() == usuario).First();


                if (pass != repass)
                {
                    ViewBag.Mensaje = "Las contraseñas no coinciden.";
                }
                else
                {

                    u.PASSWORD = pass;
                    u.CORREO = email;
                    u.CAMBIARCLAVE = 0;
                    u.ULTIMASESION = DateTime.Now;
                    db.Entry(u).State = EntityState.Modified;
                    db.SaveChanges();

                    return RedirectToAction("Index", "Inicio", null);
                }
            }
            catch
            {

            }
            return View();
        } 
        public ActionResult RecuperarClave()
        {
          

            ViewBag.Mensaje = "";
            return View();
        }

         [HttpPost]
        public ActionResult RecuperarClave(String username, String mail)
        {
            string clave = this.CreatePassword(10) + "1#";
            try
            {
                USUARIOS usuarios = db.USUARIOS.Where(i => i.USUARIO == username && i.CORREO == mail).First();
                usuarios.PASSWORD = clave;
                this.db.Entry<USUARIOS>(usuarios).State = (EntityState)16;
                this.db.SaveChanges();
                this.EnviarMail(mail, clave);
                ViewBag.Mensaje = "Se envió una nueva clave a su bandeja de correo.";
            }
            catch
            {
                ViewBag.Mensaje = "No se encontró este correo asociado a tu usuario";
            }

            
            return View();
        }
        public string CreatePassword(int length)
        {
            StringBuilder stringBuilder = new StringBuilder();
            Random random = new Random();
            while (0 < length--)
                stringBuilder.Append("abcdefghijklmnopqrstuvwxyzABCDEFGHIJKLMNOPQRSTUVWXYZ1234567890@#$_-*1234567890"[random.Next("abcdefghijklmnopqrstuvwxyzABCDEFGHIJKLMNOPQRSTUVWXYZ1234567890@#$_-*1234567890".Length)]);
            return stringBuilder.ToString();
        }

        public void EnviarMail(string correo, string clave)
        {
            try
            {
                string password = "Electrodunas123$";
                ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12;
                SmtpClient smtpClient = new SmtpClient();
                NetworkCredential networkCredential = new NetworkCredential("unaplausoparati@electrodunas.com", password);
                MailMessage message1 = new MailMessage();
                MailAddress mailAddress = new MailAddress("unaplausoparati@electrodunas.com");
                smtpClient.Host = "smtp.office365.com";
                smtpClient.Port = 587;
                smtpClient.EnableSsl = true;
                smtpClient.UseDefaultCredentials = false;
                smtpClient.Credentials = (ICredentialsByHost)networkCredential;
                smtpClient.DeliveryMethod = SmtpDeliveryMethod.Network;
                smtpClient.Timeout = 20000;
                smtpClient.TargetName = "STARTTLS/smtp.office365.com";
                message1.From = mailAddress;
                message1.IsBodyHtml = true;
                message1.Subject = "Un aplauso para ti: Reestablecer Clave";
                string str = "<p>Estimado(a)</p><p>Su nueva clave temporal es: " + clave + "</p><p>Saludos. </p><p>Un aplauso para ti. </p>";
                message1.Body = str;
                message1.To.Add(correo);
                try
                {
                    smtpClient.Send(message1);
                }
                catch (Exception ex)
                {
                    string message2 = ex.Message;
                }
            }
            catch
            {
            }
        }
        public ActionResult Reestablecer(String usuario)
        {
            USUARIOS u = db.USUARIOS.Find(usuario);

            u.PASSWORD = usuario;
            u.CAMBIARCLAVE = 1;

            try
            {
                db.Entry(u).State = EntityState.Modified;
                db.SaveChanges();
            }
            catch
            {

            }


            return RedirectToAction("Index");
        }

        public ActionResult LogOff()
        {
            FormsAuthentication.SignOut();
            return RedirectToAction("Index");
        }
    }
}