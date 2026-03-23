using System.Reflection.Metadata.Ecma335;

namespace GestionaleQuadriTest.Models
{
    public class Commessa
    {
    }


    public class AnnoAzienda
    {
        public int anno { get; set; }
        public string nome_azienda { get; set; }
    }

    public class ViewCommessa
    {
        public List<AnnoAzienda> aa { get; set; }
        public List<int> anno { get; set; }
    }



    public class Storico
    {
        public string CKY_CNT_AGENTE { get; set; }
        public string NomeAgente { get; set; }
        public string NPC_PROVV { get; set; }
        public string NMP_VALPRO_UM1 { get; set; } //provvigione
        public string NMP_VALMOV_UM1 { get; set; } //venduto
        public string CDS_CNT_RAGSOC { get; set; } // nome
        public string CKY_CNT { get; set; } // id cliente
        public string ANNO { get; set; } // anno

        public string DTT_DOC { get; set; } //data
        public string NGL_DOC { get; set; }

        public string CDS_CAT_STAT_ART { get; set; }
        public string CSG_DOC { get; set; }

        public string CKY_MERC { get; set; }

        public string CDS_MERC { get; set; }

    }

    public class Agente
    {
        public string CKY_CNT { get; set; } = string.Empty;
        public string CDS_CNT_RAGSOC { get; set; } = string.Empty;
        public string CDS_INDIR { get; set; } = string.Empty;
        public string CDS_CAP { get; set; } = string.Empty;
        public string CDS_LOC { get; set; } = string.Empty;
        public string CDS_PROV { get; set; } = string.Empty;
        public string CDS_TEL_TELEX { get; set; } = string.Empty;
        public string CDS_FAX { get; set; } = string.Empty;
        public string CDS_EMAIL { get; set; } = string.Empty;
        public string CDS_ZONA_CLFR { get; set; } = string.Empty;
    }

    public class Azienda
    {
        public string azienda { get; set; } = string.Empty;
        public string nome_azienda { get; set; } = string.Empty;
    }

    public class Commitente
    {
        public string nome_commessa { get; set; } = string.Empty;
        public string commessa { get; set; } = string.Empty;

        public int indice_commessa { get; set; } = 0;

        public int anno { get; set; } = 0;

        public int num_quadri { get; set; } = 0;
        public string data_ciclo_lavoro { get; set; } = string.Empty;
        public string note { get; set; } = string.Empty;
    }


    public class Quadro
    {
        public int commessa { get; set; } = 0;
        public string commessa_bticino { get; set; } = string.Empty;
        public int quadro { get; set; } = 0;
        public string nome_quadro { get; set; } = string.Empty;
        public string odl { get; set; } = string.Empty;
        public string data_ciclo_lavoro { get; set; } = string.Empty;
        public string nome_commessa { get; set; } = string.Empty;
        public string matricola_commessa { get; set; } = string.Empty;
        public string num_preventivo { get; set; } = string.Empty;
        public string num_ordine_bticino { get; set; } = string.Empty;
        public string identificativo_quadro { get; set; } = string.Empty;
        public int indice_quadro { get; set; } = 0;
        public string note_quadro { get; set; } = string.Empty;
        public string note_commessa { get; set; } = string.Empty;
        public int posizione_morsettiera { get; set; } = 0;
        public int posizione_risalita { get; set; } = 0;
        public string note_arrivo_linea { get; set; } = string.Empty;

        public string operatore { get; set; } = string.Empty;
        public int quadro_commessa { get; set; } = 0;
        public string anno { get; set; } = string.Empty;

        public int azienda { get; set; } = 0;
    }

    public class QuadroCicloLavoro : Quadro
    {
        public string mrc { get; set; } = string.Empty;
        public string nome_azienda { get; set; } = string.Empty;
        public string nome_su_ciclo_lavoro { get; set; } = string.Empty;

        public string offerta { get; set; } = string.Empty;
        public string indice_commessa { get; set; } = string.Empty;

        public string num_preventivo { get; set; } = string.Empty;

        public string commessa_bticino { get; set; } = string.Empty;

        //public string note_quadro { get; set; } = string.Empty;
    }

    public class xyText
    {
        public double x { get; set; } = 0;
        public double y { get; set; } = 0;
    }


    public class EditCommessa
    {
        public string commessa { get; set; } = string.Empty;
        public string note_commessa { get; set; } = string.Empty; // verrà liminato in update, è solo per visualizzare le note attuali
        public string nome_commessa { get; set; } = string.Empty;
        public string commessa_bticino { get; set; } = string.Empty;
        public string ModificaCommessa { get; set; } = string.Empty;
    }

    public class EditCommessaToSave // quando andrò a salvare nel db ("note_commessa" diventa "note")
    {
        public string note { get; set; } = string.Empty; // verrà liminato in update, è solo per visualizzare le note attuali
        public string nome_commessa { get; set; } = string.Empty;
        public string commessa_bticino { get; set; } = string.Empty;
    }




    public class QuadroEditPadre
    {
        public string nome_quadro { get; set; } = string.Empty;
        public string identificativo_quadro { get; set; } = string.Empty;
        public string num_preventivo { get; set; } = string.Empty;
        public string num_ordine_bticino { get; set; } = string.Empty;
        public string odl { get; set; } = string.Empty;
        public string note { get; set; } = string.Empty;
        public string posizione_morsettiera { get; set; } = string.Empty;
        public string posizione_risalita { get; set; } = string.Empty;
        public string note_arrivo_linea { get; set; } = string.Empty;



        public QuadroEditPadre resultQuadroEdit()
        {
            QuadroEditPadre res = new QuadroEditPadre();
            res = this;
            return res;
        }
    }
    public class QuadroEditFiglio : QuadroEditPadre 
    {
        public string quadro { get; set; } = string.Empty;


        public QuadroEditPadre result()
        {
            return resultQuadroEdit();
        }

    }

}
