using GestionaleQuadriTest.Models;
using Microsoft.AspNetCore.Mvc;
using PdfSharp.Pdf;
using PdfSharp.Pdf.IO;
using System.Text.Json;

namespace GestionaleQuadriTest.Controllers
{
    public class GeneralController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }


        public static string GetCurrentDateTime()
        {
            return DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
        }


        public static string AziendaIntervallo(string azienda)
        {
            string azienda_intervallo = azienda;
            if (azienda == "2" || azienda == "5")
            {
                azienda_intervallo = "2,5";
            }

            return azienda_intervallo;
        }



        public string SplitPage()
        {

            string dirMatrice = "./wwwroot/assets/pdf/";
            string nome_matrice = "ciclo_di_lavoro.pdf";
            string fullPathMatrice = dirMatrice + nome_matrice;

            // Get a fresh copy of the sample PDF file
            string filename = fullPathMatrice;
            // File.Copy(Path.Combine("../../../../../PDFs/", filename),Path.Combine(Directory.GetCurrentDirectory(), filename), true);

            // Open the file
            PdfDocument inputDocument = PdfReader.Open(filename, PdfDocumentOpenMode.Import);

            string name = Path.GetFileNameWithoutExtension(filename);
            for (int idx = 0; idx < inputDocument.PageCount; idx++)
            {
                // Create new document
                PdfDocument outputDocument = new PdfDocument();
                outputDocument.Version = inputDocument.Version;
                outputDocument.Info.Title =
                 System.String.Format("Page {0} of {1}", idx + 1, inputDocument.Info.Title);
                outputDocument.Info.Creator = inputDocument.Info.Creator;

                // Add the page and save it
                outputDocument.AddPage(inputDocument.Pages[idx]);
                outputDocument.Save(dirMatrice + System.String.Format("{0}{1:D2}.pdf", "ciclo_di_lavoro_p_", idx + 1).ToString());
            }


            return "split ok";
        }

        [HttpGet]
        public string SplitPageOther(string nameFile)
        {

            string dirMatrice = "./wwwroot/assets/pdf/file_generici_da_splittare/";
            string nome_matrice = $"{nameFile}";
            string fullPathMatrice = dirMatrice + nome_matrice;

            // Get a fresh copy of the sample PDF file
            string filename = fullPathMatrice;
            // File.Copy(Path.Combine("../../../../../PDFs/", filename),Path.Combine(Directory.GetCurrentDirectory(), filename), true);

            // Open the file
            PdfDocument inputDocument = PdfReader.Open(filename, PdfDocumentOpenMode.Import);

            string name = Path.GetFileNameWithoutExtension(filename);
            for (int idx = 0; idx < inputDocument.PageCount; idx++)
            {
                // Create new document
                PdfDocument outputDocument = new PdfDocument();
                outputDocument.Version = inputDocument.Version;
                outputDocument.Info.Title =
                 System.String.Format("Page {0} of {1}", idx + 1, inputDocument.Info.Title);
                outputDocument.Info.Creator = inputDocument.Info.Creator;

                // Add the page and save it
                outputDocument.AddPage(inputDocument.Pages[idx]);
                outputDocument.Save(dirMatrice + System.String.Format("{0}{1:D2}.pdf", nameFile + "_", idx + 1).ToString());
            }


            return "split ok";
        }



        // AUTENTICAZIONE E SESSION --------------------------------------------------------------------

        [HttpPost]
        public JsonResult isLogged([FromBody] User user)
        {

            if (user.username != string.Empty && user.token != string.Empty)
            {
                user.isLogged = true;
                HttpContext.Session.SetString("username", user.username);
                HttpContext.Session.SetString("token", user.token);
                HttpContext.Session.SetString("sede", user.sede);
            }

            //Utente u = new Utente();

            //  // User user = new User(); 



            //if (HttpContext.Session.GetString("token") != null)
            //{
            //    var d = HttpContext.Session.GetString("utente");

            //    u = JsonSerializer.Deserialize<Utente>(d);


            //    var username = HttpContext.Session.GetString("username");
            //    user.username = username;

            //    user.token = HttpContext.Session.GetString("token");
            //    user.isLogged = true;
            //}
            //else
            //{
            //    //LoginUser lg = new LoginUser();

            //    //if (HttpContext.Session.GetString("user") != null)
            //    //{
            //    //    var dd = HttpContext.Session.GetString("user");

            //    //    lg = JsonSerializer.Deserialize<LoginUser>(dd);

            //    //}


            //    //Console.WriteLine("Utente non loggato");
            //    //u.user = lg.username;//"Lagonigro Giuseppe";
            //    //u.role = "Admin";
            //    //u.isLogged = true;

            //    //string jsonString = JsonSerializer.Serialize(u);
            //    //HttpContext.Session.SetString("utente", jsonString);

            //}


            return Json(user);
        }

        [HttpPost]
        public JsonResult Authentication([FromBody] LoginUser LoginUser)
        {
            User user = new User();
            user.username = LoginUser.username;
            user.token = "AGXTG2026";
            user.sede = LoginUser.sede;
            user.isLogged = true;

            string jsonString = JsonSerializer.Serialize(user);
            HttpContext.Session.SetString("utente", jsonString);


            // uso questi due ----------------------------------------------
            HttpContext.Session.SetString("username", user.username);
            HttpContext.Session.SetString("token", user.token);
            HttpContext.Session.SetString("sede", user.sede);
            // ---u---------------------------------------------------------

            return Json(user);
        }

        public IActionResult Logout()
        {
            //HttpContext.Session.Remove("utente");
            //HttpContext.Session.Remove("user");
            //HttpContext.Session.Remove("username");
            //HttpContext.Session.Remove("token");
            HttpContext.Session.Clear();

            return View();

        }

        public static Utente GetUtente(HttpContext httpContext)
        {

            Utente u = new Utente();
            var d = httpContext.Session.GetString("utente");

            u = JsonSerializer.Deserialize<Utente>(d);

            return u;
        }
    }
}
