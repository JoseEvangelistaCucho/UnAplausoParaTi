using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Mail;
using System.Web;
using System.Web.Mvc;
using UnAplausoParaTi.Models;

namespace UnAplausoParaTi.Controllers
{
    public class InicioController : Controller
    {
        GTIRECONOCIMIENTOEntities db = new GTIRECONOCIMIENTOEntities();

        // GET: Inicio
        [Authorize]
        public ActionResult Index()
        {
            ViewBag.Mensaje = "";
            return View();
        }
        [Authorize]
        public ActionResult CambiarClave()
        {
            ViewBag.Mensaje = "";
            return View();
        }
        [Authorize]
        [HttpPost]
        public ActionResult CambiarClave(String oldpassword, String newpassword, String newpassword2)
        {
            String dni = User.Identity.Name;
            var usuario = db.USUARIOS.Where(i => i.USUARIO == dni).First();
            if (newpassword != newpassword2)
            {
                ViewBag.Mensaje = "Las contraseñas no coinciden";
            }else if (usuario.PASSWORD != oldpassword)
            {
                ViewBag.Mensaje = "Las contraseña actual no es correcta";
            }else if (newpassword.Length<8)
            {
                ViewBag.Mensaje = "La contraseña no puede ser menor a 8 caracteres.";
            }
            else
            {
                usuario.PASSWORD = newpassword;
                this.db.Entry<USUARIOS>(usuario).State = (System.Data.EntityState)16;
                this.db.SaveChanges();
                ViewBag.Mensaje = "La contraseña fue modificada satisfactoriamente.";
            }

            return View();
        }
        [Authorize]
        public ActionResult MisMedallas()
        {
            String doc = User.Identity.Name;
            String query = @"select 'PROPIO' as tipo,  r.DADOPOR as nombre, r.id,r.GRUPAL,r.GRUPOID,m.ICONO,r.DADOFECHA as fecha from [GTIREC].[RECONOCIMIENTOS]  r
            inner join GTIREC.MEDALLAS m on m.ID = r.MEDALLA
            where r.DOCUMENTO = '" + doc + @"'
            UNION ALL
            select 'DADO' as tipo, r.nombre,  r.id, r.GRUPAL,r.GRUPOID,m.ICONO,r.DADOFECHA from[GTIREC].[RECONOCIMIENTOS] r
            inner join GTIREC.MEDALLAS m on m.ID= r.MEDALLA where r.GRUPAL= 0 and r.DADODOC= '" + doc + @"'
            UNION ALL
            select 'DADO' as tipo, STUFF((SELECT ', ' + Nombre FROM GTIREC.RECONOCIMIENTOS p2 WHERE p2.GRUPOID = r.GRUPOID
            FOR XML PATH('')), 1, 2, '') AS NombresCombinados,  0,r.GRUPAL, r.GRUPOID,m.ICONO,r.DADOFECHA from[GTIREC].[RECONOCIMIENTOS] r
            inner join GTIREC.MEDALLAS m on m.ID= r.MEDALLA where r.GRUPAL= 1 and r.DADODOC= '" + doc + "'   group by    r.GRUPAL,r.GRUPOID, m.ICONO, r.DADOFECHA";

            IEnumerable<ETDS_MEDALLAS> lo = db.Database.SqlQuery<ETDS_MEDALLAS>(query); 

            return View(lo); 
        }

        [Authorize]
        public ActionResult _Detalle( Decimal id, String grupoid, String tipo)
        {

            if (tipo == "G")
            {
                return View(db.RECONOCIMIENTOS.Where(i=>i.GRUPOID==grupoid)); 
            }

            return View(db.RECONOCIMIENTOS.Where(i=>i.ID==id));
        }
        [Authorize]
        public ActionResult Otorgar()
        {

            String dni = User.Identity.Name;
            IList<String> ndb = db.LISTAEMPLEADOS.Where(i => i.DOCUMENTO_IDENTIDAD != "" && i.DOCUMENTO_IDENTIDAD != dni).Select(i => i.APELIIDOS_Y_NOMBRES).Distinct().ToList();
  
            ViewBag.LRESPONSABLE = ndb;

            return View();
        }
        [Authorize]
        public ActionResult OtorgarGrupal()
        {
            String dni = User.Identity.Name;
            IList<String> ndb = db.LISTAEMPLEADOS.Where(i => i.DOCUMENTO_IDENTIDAD != "" && i.DOCUMENTO_IDENTIDAD != dni).Select(i => i.APELIIDOS_Y_NOMBRES).Distinct().ToList();
       

            ViewBag.LRESPONSABLE = ndb;
             
            return View();
        }
        
        public JsonResult BuscarPersona(String nombredni)
        {
            String[] cadena = new string[6];

            try
            { 
                    LISTAEMPLEADOS e = db.LISTAEMPLEADOS.Where(i => i.APELIIDOS_Y_NOMBRES.ToUpper() == nombredni || i.DOCUMENTO_IDENTIDAD == nombredni).First();
                    cadena[0] = "SI";
                    cadena[1] = e.APELIIDOS_Y_NOMBRES;
                    cadena[2] = e.RAZON_SOCIAL;
                    cadena[3] = e.GERENCIA;
                    cadena[4] = e.DESC_DEPARTAMENTO;
                    cadena[5] = e.DOCUMENTO_IDENTIDAD; 
            }
            catch
            {
                cadena[0] = "NO";
            }


            return Json(cadena);
        }

        public class Salida
        {
            public bool success { get; set; }
            public string description { get; set; }
        }

        public JsonResult OtorgarIndividual( String documento, decimal medalla, String comentario)
        {
            RECONOCIMIENTOS rECONOCIMIENTOS = new RECONOCIMIENTOS();
            Salida salida = new Salida { success=false,description="" };
            if (comentario.Length > 1000)
            {
                comentario = comentario.Substring(0, 1000);
            }
            String dni = User.Identity.Name;

            if (documento == dni)
            {

                salida.success = false;
                salida.description = "No puedes auto otorgarte una medalla.";
                IList<String> ndb = db.LISTAEMPLEADOS.Where(i => i.DOCUMENTO_IDENTIDAD != "" && i.DOCUMENTO_IDENTIDAD != dni).Select(i => i.APELIIDOS_Y_NOMBRES).Distinct().ToList();

                ViewBag.LRESPONSABLE = ndb;
                return Json(salida);
            }

            LISTAEMPLEADOS usuario = db.LISTAEMPLEADOS.Where(i => i.DOCUMENTO_IDENTIDAD != "" && i.DOCUMENTO_IDENTIDAD == dni).First();
            LISTAEMPLEADOS emp = db.LISTAEMPLEADOS.Where(i => i.DOCUMENTO_IDENTIDAD != "" && i.DOCUMENTO_IDENTIDAD == documento).First();

            String doc = documento;
            rECONOCIMIENTOS.DADOPOR = usuario.APELIIDOS_Y_NOMBRES;
            rECONOCIMIENTOS.DADODOC = dni;
            rECONOCIMIENTOS.DADOEMPRESA = usuario.RAZON_SOCIAL;
            rECONOCIMIENTOS.DADOAREA = usuario.DESC_DEPARTAMENTO;
            rECONOCIMIENTOS.DADOGERENCIA = usuario.GERENCIA;
            rECONOCIMIENTOS.MEDALLA = medalla;
            rECONOCIMIENTOS.COMENTARIO = comentario;

            rECONOCIMIENTOS.DOCUMENTO = documento;
            rECONOCIMIENTOS.NOMBRE = emp.APELIIDOS_Y_NOMBRES;
            rECONOCIMIENTOS.GERENCIA = emp.GERENCIA;
            rECONOCIMIENTOS.AREA = emp.DESC_DEPARTAMENTO;
            rECONOCIMIENTOS.EMPRESA = emp.RAZON_SOCIAL;
            rECONOCIMIENTOS.GRUPAL = 0;
            rECONOCIMIENTOS.GRUPOID = "";
            rECONOCIMIENTOS.DADOFECHA = DateTime.Now;

            Decimal maxid = 1;
            DateTime fechar = DateTime.Now;
            try
            {
                maxid = db.RECONOCIMIENTOS.Max(i => i.ID) + 1;
            }
            catch
            {

            }
            rECONOCIMIENTOS.ID = maxid;
             
           
            try
            {
                //if (archivo != null)
                //{
                //    string fileName = Path.GetFileName(archivo.FileName);
                //    rECONOCIMIENTOS.ADJUNTO = fileName;
                //    string path = "";
                //    System.IO.Directory.CreateDirectory(Server.MapPath("~/adjuntos/" + maxid + "/"));
                //    path = Path.Combine(Server.MapPath("~/adjuntos/" + maxid + "/"), fileName);
                //    archivo.SaveAs(path);
                //}
                try
                {
                    db.RECONOCIMIENTOS.Add(rECONOCIMIENTOS);
                    db.SaveChanges();

                    try
                    {
                        EnviarMail(doc, User.Identity.Name, medalla, comentario, fechar);
                    }
                    catch
                    {

                    }
                    salida.success = true;
                    salida.description = "La medalla ha sido otorgada satisfactoriamente";
                }
                catch(Exception err)
                {
                    salida.success = false;
                    salida.description = err.Message;
                }
            }
            catch
            {

            }
             return Json(salida);
        }
        public static string GenerarToken()
        {
            const string chars = "ABCDEFGHIJKLMNOPQRSTUVWXYZabcdefghijklmnopqrstuvwxyz";
            Random random = new Random();
            return new string(Enumerable.Repeat(chars, 8)
                .Select(s => s[random.Next(s.Length)]).ToArray());
        }
        public JsonResult OtorgarGrupo(String documento, decimal medalla, String comentario)
        {
            if (comentario.Length > 1000)
            {
                comentario = comentario.Substring(0, 1000);
            }
            String token = GenerarToken();
            Salida salida = new Salida { success = false, description = "" };
            String cadena = documento.Replace("[", "").Replace("]",",");
            cadena = cadena.Substring(0, cadena.Length - 1);
            String[] lista = cadena.Split(',');
            String dni = User.Identity.Name;

            LISTAEMPLEADOS usuario = db.LISTAEMPLEADOS.Where(i => i.DOCUMENTO_IDENTIDAD != "" && i.DOCUMENTO_IDENTIDAD == dni).First();

            foreach (var per in lista)
            {
                RECONOCIMIENTOS rECONOCIMIENTOS = new RECONOCIMIENTOS();

               
                if (per == dni)
                {

                    salida.success = false;
                    salida.description = "No puedes auto otorgarte una medalla.";
                    IList<String> ndb = db.LISTAEMPLEADOS.Where(i => i.DOCUMENTO_IDENTIDAD != "" && i.DOCUMENTO_IDENTIDAD != dni).Select(i => i.APELIIDOS_Y_NOMBRES).Distinct().ToList();

                    ViewBag.LRESPONSABLE = ndb;
                    return Json(salida);
                }

                LISTAEMPLEADOS emp = db.LISTAEMPLEADOS.Where(i => i.DOCUMENTO_IDENTIDAD != "" && i.DOCUMENTO_IDENTIDAD == per).First();

                String doc = per;
                rECONOCIMIENTOS.DADOPOR = usuario.APELIIDOS_Y_NOMBRES;
                rECONOCIMIENTOS.DADODOC = dni;
                rECONOCIMIENTOS.DADOEMPRESA = usuario.RAZON_SOCIAL;
                rECONOCIMIENTOS.DADOAREA = usuario.DESC_DEPARTAMENTO;
                rECONOCIMIENTOS.DADOGERENCIA = usuario.GERENCIA;
                rECONOCIMIENTOS.MEDALLA = medalla;
                rECONOCIMIENTOS.COMENTARIO = comentario;

                rECONOCIMIENTOS.DOCUMENTO = per;
                rECONOCIMIENTOS.NOMBRE = emp.APELIIDOS_Y_NOMBRES;
                rECONOCIMIENTOS.GERENCIA = emp.GERENCIA;
                rECONOCIMIENTOS.AREA = emp.DESC_DEPARTAMENTO;
                rECONOCIMIENTOS.EMPRESA = emp.RAZON_SOCIAL;
                rECONOCIMIENTOS.GRUPAL = 1;
                rECONOCIMIENTOS.GRUPOID = token;
                rECONOCIMIENTOS.DADOFECHA = DateTime.Now;

                Decimal maxid = 1;
                DateTime fechar = DateTime.Now;
                try
                {
                    maxid = db.RECONOCIMIENTOS.Max(i => i.ID) + 1;
                }
                catch
                {

                }
                rECONOCIMIENTOS.ID = maxid;


                try
                {
                    db.RECONOCIMIENTOS.Add(rECONOCIMIENTOS);
                    db.SaveChanges();

                    try
                    {
                        EnviarMail(doc, User.Identity.Name, medalla, comentario, fechar);
                    }
                    catch
                    {

                    }
                    salida.success = true;
                    salida.description = "La medalla ha sido otorgada satisfactoriamente";
                }
                catch (Exception err)
                {
                    salida.success = false;
                    salida.description = err.Message;
                }
            }
            return Json(salida);
        }

        public void EnviarMail(String doc, String dadopor, Decimal idmedalla, String comentario, DateTime fecha)
        {
            String medalla = db.MEDALLAS.Find(idmedalla).DESCRIPCION;

            LISTAEMPLEADOS dador = db.LISTAEMPLEADOS.Where(i => i.DOCUMENTO_IDENTIDAD == dadopor).First();
            LISTAEMPLEADOS reconocido = db.LISTAEMPLEADOS.Where(i => i.DOCUMENTO_IDENTIDAD == doc).First();

            String correo = db.USUARIOS.Where(i => i.USUARIO == doc).First().CORREO;
            String cc = "";
            try
            {
                JEFATURAS j = db.JEFATURAS.Where(i => i.JEFATURA == reconocido.DEPARTAMENTO).First();

                var jefesArea = db.LISTAEMPLEADOS
                    .Where(i => i.GERENCIA == reconocido.GERENCIA
                      && i.PUESTO.StartsWith("J")
                    ).ToList();

                bool jefeDirecto = false;

                USUARIOS jefe = new USUARIOS();
                if (jefesArea.Count > 0)
                {
                    var jefeArea = jefesArea.Where(x => x.DEPARTAMENTO.Equals(reconocido.DEPARTAMENTO)).FirstOrDefault();

                    jefe = db.USUARIOS.Where(i => i.USUARIO == jefeArea.EMPLEADO).First();
                    jefeDirecto = string.IsNullOrEmpty(jefe.CORREO);

                }

                if(jefeDirecto)
                {
                    jefe = db.USUARIOS.Where(i => i.USUARIO == j.GERENTE).First();
                }

                cc = jefe.CORREO;

            }
            catch
            {

            }
            if (reconocido.DESC_PUESTO.StartsWith("GERENTE"))
            {
                cc = "esanmiguel@electrodunas.com";
            }
            try
            {
                System.Net.ServicePointManager.SecurityProtocol = System.Net.SecurityProtocolType.Tls12;
                String clave = "Electrodunas123$";
                SmtpClient smtpClient = new SmtpClient();
                NetworkCredential smtpCredentials = new NetworkCredential("unaplausoparati@electrodunas.com", clave);

                MailMessage message = new MailMessage();
                MailAddress fromAddress = new MailAddress("unaplausoparati@electrodunas.com");
                // MailAddress toAddress = new MailAddress("arturoqa12@outlook.com");

                String bcc = cc;
                smtpClient.Host = "smtp.office365.com";
                smtpClient.Port = 587;
                smtpClient.EnableSsl = true;
                smtpClient.UseDefaultCredentials = false;
                smtpClient.Credentials = smtpCredentials;
                smtpClient.DeliveryMethod = SmtpDeliveryMethod.Network;
                smtpClient.Timeout = 20000;
                smtpClient.TargetName = "STARTTLS/smtp.office365.com";
                message.From = fromAddress;
                message.IsBodyHtml = true;
                message.Subject = "Un aplauso para ti: Has recibido una medalla de " + medalla;
                String nhtml = @"<p>Estimado(a) " + reconocido.APELIIDOS_Y_NOMBRES + "</p>" +
                  @"<p>Se notifica que se le otorgó una medalla de " + medalla + " :</p>" +
                  @"<p>Otorgado por: " + dador.APELIIDOS_Y_NOMBRES + "</p>" +
                  @"<p>Empresa: " + dador.RAZON_SOCIAL + " </p>" +
                  @"<p>Gerencia: " + dador.GERENCIA + " </p>" +
                  @"<p>Area: " + dador.DESC_DEPARTAMENTO + " </p>" +
                  @"<p>Fecha: " + fecha + " </p>" +
                  @"<p>Comentario:  " + comentario + " </p><br><br>" +
                  @"<p>Saludos. </p>" +
                  @"<p>Un aplauso para ti. </p>";

                message.Body = nhtml;
                message.To.Add(correo);

                if (bcc != "")
                {
                    message.CC.Add(bcc);
                }

                try
                {
                    smtpClient.Send(message);
                }
                catch (Exception rr)
                {
                    string error = rr.Message;
                }
            }
            catch
            {

            }


        }


    }
}