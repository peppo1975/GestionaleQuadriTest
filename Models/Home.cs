namespace GestionaleQuadriTest.Models
{
    public class Home
    {
    }

    public class LoginUser
    {
        public string username { get; set; } = string.Empty;
        public string password { get; set; } = string.Empty;
        public string sede { get; set; } = string.Empty;
    }
    public class Token
    {
        public string value { get; set; } = string.Empty;
    }

    public class Utente
    {
        public string user { get; set; } = string.Empty;
        public string role { get; set; } = string.Empty;
        public bool isLogged { get; set; } = false;
    }

    public class User
    {
        public string username { get; set; } = string.Empty;
        public string token { get; set; } = string.Empty;
        public string sede { get; set; } = string.Empty;
        public string role { get; set; } = string.Empty;
        public bool isLogged { get; set; } = false;

    }
}
