namespace GestionaleQuadriTest.Models
{
    public class CicloLavoro
    {
    }



    public class bticino_info
    {
        public string azienda { get; set; } = string.Empty;
        public string nome_commessa { get; set; } = string.Empty;
        public string commessa_bticino { get; set; } = string.Empty;
        public string data_ciclo_lavoro { get; set; } = string.Empty;
    }

    public class secsun_info : bticino_info
    {
        //public string data_ciclo_lavoro { get; set; } = string.Empty;
    }


    public class object_azienda : secsun_info
    {
       public string note { get; set; } = string.Empty;
    }

    public class bticino_quadri_info
    {
        public string nome_quadro { get; set; } = string.Empty;
        public string num_preventivo { get; set; } = string.Empty;
        public string num_ordine_bticino { get; set; } = string.Empty;
        public string odl { get; set; } = string.Empty;
    }


    public class secsun_quadri_info : bticino_quadri_info
    {
        public string identificativo_quadro { get; set; } = string.Empty;
    }

    public class object_quadro : secsun_quadri_info
    {
        public int commessa { get; set; } = 0;
        public int indice_quadro { get; set; } = 0;
        public int quadro_commessa { get; set; } = 0;
        public string operatore { get; set; } = string.Empty;
    }

    public class QuadriCicloLavoro
    {
        public int commessa { get; set; } = 0;
        public object_azienda azienda { get; set; } = new object_azienda();
        public List<object_quadro> lista_quadri { get; set; } = new List<object_quadro>();
    }

    public class NewCommessa
    {   
        public int commessa { get; set; } = 0;

    }


    public class FilePdf
    {
        public string[] quadro { get; set; } = {};
  
    }


    public struct myStruct
    {
        public string name { get; set; }
        public int age { get; set; }
        public string location { get; set; }
    }
}
