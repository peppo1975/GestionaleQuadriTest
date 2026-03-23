using GestionaleQuadriTest.Models;
using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;
using System.Reflection;

namespace GestionaleQuadriTest.Controllers
{
    public class CommesseController : Controller
    {
        public IActionResult Index()
        {


            ViewCommessa vc = new ViewCommessa();

            string query = "SELECT commesse.azienda,\r\n       nome_azienda,\r\n       anno\r\nFROM   gestionale_quadri.commesse\r\n       JOIN gestionale_quadri.aziende\r\n         ON gestionale_quadri.aziende.azienda = gestionale_quadri.commesse.azienda\r\nGROUP  BY nome_azienda,\r\n          anno,\r\n          commesse.azienda\r\nORDER  BY anno DESC,\r\n          nome_azienda ASC";

            List<AnnoAzienda> aa = DatabaseController.SELECT_GET_LIST<AnnoAzienda>(query);

            vc.aa = aa;

            vc.anno = aa.Select(X => X.anno).Distinct().ToList();

            ViewData["ViewCommessa"] = vc;

            return View();
        }


        [HttpGet]
        public JsonResult AziendeAnno(string id)
        {
            List<Azienda> az = new List<Azienda>();

            string query = $"SELECT gestionale_quadri.commesse.azienda,\r\n       gestionale_quadri.aziende.nome_azienda\r\nFROM   gestionale_quadri.commesse\r\n       INNER JOIN gestionale_quadri.aziende\r\n               ON gestionale_quadri.commesse.azienda =\r\n                  gestionale_quadri.aziende.azienda\r\nWHERE  anno = '{id}'\r\nGROUP  BY gestionale_quadri.commesse.azienda,\r\n          gestionale_quadri.aziende.nome_azienda\r\nORDER  BY gestionale_quadri.aziende.nome_azienda ASC ";

            az = DatabaseController.SELECT_GET_LIST<Azienda>(query);

            //UserModel data = new UserModel() { Age = 12, FirstName = "Lagonigro", LastName = "Giuseppe", Id = 234 };

            // test here!
            Debug.Assert(az != null);

            return Json(az);
        }


        [HttpGet]
        public JsonResult AziendeAnnoCommesse(string anno, string azienda)
        {
            List<Commitente> cm = new List<Commitente>();
            List<Commitente> distinct = new List<Commitente>();
            string query = $"SELECT  (SELECT COUNT(commessa) FROM gestionale_quadri.quadri WHERE gestionale_quadri.quadri.commessa = gestionale_quadri.commesse.commessa) as num_quadri , *  FROM [gestionale_quadri].[commesse] " +
                                $" WHERE anno = '{anno}' AND azienda = '{azienda}' AND ciclo_lavoro = 'Y' " +
                                $" ORDER BY COMMESSA desc";

            cm = DatabaseController.SELECT_GET_LIST<Commitente>(query);

            // distinct = cm.GroupBy(x=>x.commessa).Select(grp => grp.FirstOrDefault()).ToList();

            return Json(cm);
        }

        [HttpGet]
        public JsonResult CommessaDettaglio(string id)
        {
            List<Quadro> q = new List<Quadro>();

            string readText = System.IO.File.ReadAllText("wwwroot/assets/files/query_commessa_dettaglio.sql");

            string query = readText.Replace("@id@", id);

            q = DatabaseController.SELECT_GET_LIST<Quadro>(query);

            return Json(q);
        }



        [HttpPost]
        public void ModificaCommessa([FromBody] EditCommessa edit)
        {
            EditCommessaToSave  editTosave = new EditCommessaToSave();

            Type t = editTosave.GetType();

            editTosave.note = edit.note_commessa;

            editTosave.nome_commessa = edit.nome_commessa;
            editTosave.commessa_bticino = edit.commessa_bticino;

            string filter = $"commessa={edit.commessa}";

            DatabaseController.EDIT("commesse",editTosave,filter);


            //string readText = System.IO.File.ReadAllText("wwwroot/assets/files/query_modifica_commessa.sql");
            //string query = readText.Replace("@id@", id);
            //DatabaseController.INSERT_UPDATE_DELETE(query);

        }

        [HttpPost]
        public QuadroEditPadre EditQuadro([FromBody] QuadroEditFiglio obj)
        {
            // capire perche non funziona il casting esplicito
           // QuadroEditPadre q = new QuadroEditPadre();
            //QuadroEditFiglio sss = new QuadroEditFiglio();
            //sss = obj;
            //qqq = (QuadroEditPadre)sss;
         
            QuadroEditPadre  qp =new QuadroEditPadre();

            qp.nome_quadro = obj.nome_quadro;
            qp.identificativo_quadro = obj.identificativo_quadro;
            qp.num_preventivo = obj.num_preventivo;
            qp.num_ordine_bticino = obj.num_ordine_bticino;
            qp.odl       = obj.odl;
            qp.note = obj.note;
            qp.posizione_morsettiera = obj.posizione_morsettiera;
            qp.posizione_risalita = obj.posizione_risalita;
            qp.note_arrivo_linea = obj.note_arrivo_linea;


            DatabaseController.EDIT("quadri", qp, $"quadro={obj.quadro}");
        
            return obj;
        }
    }
}
