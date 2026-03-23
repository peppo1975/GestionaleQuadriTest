using GestionaleQuadriTest.Models;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using System.Runtime.InteropServices.JavaScript;
using System.Text.Json;


namespace GestionaleQuadriTest.Controllers
{

    public class CicloLavoroController : Controller
    {

        public CicloLavoroController()
        {
            //GeneralController generalController = new GeneralController();
            //generalController.isLogged();
        }
        public IActionResult Index()
        {
            return View();
        }

        [HttpPost]
        public JsonResult Add([FromBody] QuadriCicloLavoro cicloLavoro)
        {
            int commessa = cicloLavoro.commessa;

            JsonResult result = new JsonResult(new { success = false, message = "Errore durante l'elaborazione della richiesta." });

            switch (commessa)
            {
                case 0:// nuova commessa

                    Console.WriteLine("Esecuzione azione per commessa 0");
                    result = this.NuovaCommessa(cicloLavoro);
                    break;

                default: // commessa gia inserita ma non indicata come ciclo lavoro

                    //Console.WriteLine("Esecuzione azione di default per altre commesse");
                    break;
            }

            return result;
        }

        private JsonResult NuovaCommessa(QuadriCicloLavoro cicloLavoro)
        {
            string readText = System.IO.File.ReadAllText("wwwroot/assets/files/query_insert_commessa.sql");
            //tring query = string.Format(readText, cicloLavoro.azienda.azienda, cicloLavoro.azienda.nome_commessa, cicloLavoro.azienda.commessa_bticino, cicloLavoro.azienda.data_ciclo_lavoro);
            //
            string azienda_intervallo = GeneralController.AziendaIntervallo(cicloLavoro.azienda.azienda);

            string query = readText.Replace("@azienda@", cicloLavoro.azienda.azienda)
                .Replace("@nome_commessa@", cicloLavoro.azienda.nome_commessa.Replace("'", "''"))
                .Replace("@commessa_bticino@", cicloLavoro.azienda.commessa_bticino.Replace("'", "''"))
                .Replace("@data_ciclo_lavoro@", cicloLavoro.azienda.data_ciclo_lavoro.Replace("'", "''"))
                .Replace("@note@", cicloLavoro.azienda.note.Replace("'", "''"))
                .Replace("@azienda_intervallo@", azienda_intervallo.Replace("'", "''"));

            List<NewCommessa> newCommessa = DatabaseController.SELECT_GET_LIST<NewCommessa>(query);
            Console.WriteLine("Nuova commessa inserita con ID: " + newCommessa[0].commessa);

           return this.NuovoQuadro(newCommessa[0], cicloLavoro);
        }

        private JsonResult NuovoQuadro(NewCommessa newCommessa, QuadriCicloLavoro cicloLavoro)
        {
            string data_ciclo_lavoro = cicloLavoro.azienda.data_ciclo_lavoro;
            string azienda_intervallo = GeneralController.AziendaIntervallo(cicloLavoro.azienda.azienda);

            List<string> totQuadri = new List<string>();

            Utente u = GeneralController.GetUtente(HttpContext);


            cicloLavoro.lista_quadri.ForEach(quadro =>
            {
                quadro.operatore = u.user;

                List<string> c = quadro.GetType().GetProperties().Select(p => p.Name).ToArray().ToList();

                string columns = String.Join(", ", c); // ottieni i nomi delle proprietà come stringa separata da virgole

                string readText = System.IO.File.ReadAllText("wwwroot/assets/files/query_insert_quadro.sql");

                string query = readText.Replace("@columns@", columns.ToString())
                    .Replace("@commessa@", newCommessa.commessa.ToString())
                    .Replace("@identificativo_quadro@", quadro.identificativo_quadro.Replace("'", "''"))
                    .Replace("@nome_quadro@", quadro.nome_quadro.Replace("'", "''"))
                    .Replace("@num_preventivo@", quadro.num_preventivo.Replace("'", "''"))
                    .Replace("@num_ordine_bticino@", quadro.num_ordine_bticino.Replace("'", "''"))
                    .Replace("@odl@", quadro.odl.Replace("'", "''"))
                    .Replace("@operatore@", quadro.operatore.Replace("'", "''"))
                    .Replace("@data_ciclo_lavoro@", data_ciclo_lavoro.Replace("'", "''"))
                    .Replace("@azienda_intervallo@", azienda_intervallo.Replace("'", "''"))
                    ;

                string idQuadro =  DatabaseController.GenericQuery(query);

                totQuadri.Add(idQuadro);

                //var quadroId =  DatabaseController.SELECT_GET_LIST<string>(query);

            });

            ControlPanelController cp = new ControlPanelController();

            JsonResult pdfToPrint = cp.pdfSharp(totQuadri.ToArray());

            return pdfToPrint;

        }
    }
}
