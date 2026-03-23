using System.Diagnostics;
using System.Text.Json;
using GestionaleQuadriTest.Models;
using Microsoft.AspNetCore.Mvc;

namespace GestionaleQuadriTest.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;

        public HomeController(ILogger<HomeController> logger)
        {
            _logger = logger;
        }

        public IActionResult Index()
        {
            return View();
        }

        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }

        public IActionResult Login()
        {
            return View();

        }

        //[HttpPost]
        //public JsonResult SetCookie([FromBody] LoginUser user)
        //{
        //    string jsonString = JsonSerializer.Serialize(user);
        //    HttpContext.Session.SetString("user", jsonString);

        //    //Utente p = new Utente();
        //    //p.user = user.username;
        //    //string jsonStringUtente = JsonSerializer.Serialize(p);
        //    //HttpContext.Session.SetString("utente", jsonStringUtente);

        //    //var d = HttpContext.Session.GetString("user");

        //    // test here!
        //    Token t = new Token();
        //    t.value = "XXXTOKENYYYY";
        //    return Json(t);
        //}
    }
}
