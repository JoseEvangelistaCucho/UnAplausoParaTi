using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using UnAplausoParaTi.Models;

namespace UnAplausoParaTi.Controllers
{
    public class AdministracionController : Controller
    {
        // GET: Administracion
        GTIRECONOCIMIENTOEntities db = new GTIRECONOCIMIENTOEntities();
        // GET: Administracion
        [Authorize]
        public ActionResult Index()
        {
           

            String query1 = "select TOP 10 r.NOMBRE as nombre,  count(*) as cantidad from GTIREC.RECONOCIMIENTOS r WHERE r.MEDALLA in (1,6,8,9,10) group by r.NOMBRE  order by 2 desc";
            String query2 = "select TOP 10 r.DADOPOR as nombre, count(*) as cantidad from GTIREC.RECONOCIMIENTOS r WHERE r.MEDALLA in (1,6,8,9,10) group by r.DADOPOR order by 2 desc ";

            String query3 = "select m.DESCRIPCION as nombre,m.ID as medalla,m.icono, count(*) as cantidad from GTIREC.RECONOCIMIENTOS r  inner join GTIREC.MEDALLAS m on m.ID = r.MEDALLA WHERE r.MEDALLA in (1,6,8,9,10) group by m.DESCRIPCION,m.ID,m.ICONO order by 3 desc";
            String query4 = "select r.NOMBRE as nombre ,u.MANDO as mando, count(*) as cantidad from GTIREC.RECONOCIMIENTOS r inner join GTIREC.USUARIOS u on u.USUARIO = r.DOCUMENTO WHERE r.MEDALLA in (1,6,8,9,10) group by r.NOMBRE,u.MANDO order by 2,3 desc ";

            String query5 = "";
            IEnumerable<ETDS_NOMINADOS> lo = db.Database.SqlQuery<ETDS_NOMINADOS>(query1);
            IEnumerable<ETDS_NOMINADOS> lo2 = db.Database.SqlQuery<ETDS_NOMINADOS>(query2);
            IEnumerable<ETDS_CATEGORIAS> lo3 = db.Database.SqlQuery<ETDS_CATEGORIAS>(query3);
            IEnumerable<ETDS_NOMINADOSX> lo4 = db.Database.SqlQuery<ETDS_NOMINADOSX>(query4);
            IEnumerable<RECONOCIMIENTOS> lo5 = db.RECONOCIMIENTOS.ToList();

            ViewBag.R_NOMINADOS = lo;
            ViewBag.R_NOMINAS = lo2;
            ViewBag.R_CATEGORIAS = lo3;
            ViewBag.R_NOMINADOSX = lo4;
            ViewBag.R_MEDALLAS = lo5;
            return View();
        }
        [Authorize]
        public ActionResult MiEquipo()
        {
            
            String doc = Session["Usuario"].ToString();

            String query1 = "select TOP 10 r.NOMBRE as nombre,  count(*) as cantidad from GTIREC.RECONOCIMIENTOS r " +
                "where  r.MEDALLA in (1,6,8,9,10) and r.DOCUMENTO in (select l.DOCUMENTO_IDENTIDAD from LISTAEMPLEADOS l where l.DEPARTAMENTO in (select jefatura from GTIREC.JEFATURAS where responsable = '" + doc + "' or gerente = '" + doc + "')) " +
                "group by r.NOMBRE  order by 2 desc";

            String query2 = "select TOP 10 r.DADOPOR as nombre, count(*) as cantidad from GTIREC.RECONOCIMIENTOS r " +
                "where   r.MEDALLA in (1,6,8,9,10)  and r.DADODOC in (select l.DOCUMENTO_IDENTIDAD from LISTAEMPLEADOS l where l.DEPARTAMENTO in (select jefatura from GTIREC.JEFATURAS where responsable = '" + doc + "' or gerente = '" + doc + "')) " +
                "group by r.DADOPOR order by 2 desc ";

            String query3 = "select m.DESCRIPCION as nombre,m.ID as medalla, count(*) as cantidad from GTIREC.RECONOCIMIENTOS r " +
                "inner join GTIREC.MEDALLAS m on m.ID = r.MEDALLA " +
                "where   r.MEDALLA in (1,6,8,9,10)  and r.DOCUMENTO in (select l.DOCUMENTO_IDENTIDAD from LISTAEMPLEADOS l where l.DEPARTAMENTO in (select jefatura from GTIREC.JEFATURAS where responsable = '" + doc + "' or gerente = '" + doc + "')) " +
                "group by m.DESCRIPCION,m.ID order by 3 desc";

            String query4 = "select * from GTIREC.RECONOCIMIENTOS r   " +
                "where   r.MEDALLA in (1,6,8,9,10)  and r.DOCUMENTO in (select l.DOCUMENTO_IDENTIDAD from LISTAEMPLEADOS l where l.DEPARTAMENTO in (select jefatura from GTIREC.JEFATURAS where responsable = '" + doc + "' or gerente = '" + doc + "')) ";

            IEnumerable<ETDS_NOMINADOS> lo = db.Database.SqlQuery<ETDS_NOMINADOS>(query1);
            IEnumerable<ETDS_NOMINADOS> lo2 = db.Database.SqlQuery<ETDS_NOMINADOS>(query2);
            IEnumerable<ETDS_CATEGORIAS> lo3 = db.Database.SqlQuery<ETDS_CATEGORIAS>(query3);
            IEnumerable<RECONOCIMIENTOS> lo4 = db.Database.SqlQuery<RECONOCIMIENTOS>(query4);

            ViewBag.R_NOMINADOS = lo;
            ViewBag.R_NOMINAS = lo2;
            ViewBag.R_CATEGORIAS = lo3;
            ViewBag.R_MEDALLAS = lo4;
            ViewBag.R_DESC = db.MEDALLAS.ToList();
            return View();
        }
    }
}