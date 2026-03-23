using GestionaleQuadriTest.Models;
using Microsoft.AspNetCore.Mvc;
using PdfSharp.Drawing;
using PdfSharp.Drawing.Layout;
using PdfSharp.Fonts;
using PdfSharp.Pdf;
using PdfSharp.Pdf.IO;
using PdfSharp.Quality;
using System.Diagnostics;
using System.Drawing;
using System.Xml.Linq;
using static System.Net.Mime.MediaTypeNames;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace GestionaleQuadriTest.Controllers
{
    public class ControlPanelController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }



        [HttpPost]
        public JsonResult PdfBrowser([FromBody] FilePdf filePdf)
        {
            return pdfSharp(filePdf.quadro);
        }


        //[HttpGet]
        //public JsonResult pdfSharp(string quadro)

        [HttpGet]
        public JsonResult pdfSharp(string[] filePdf)
        {
            GlobalFontSettings.UseWindowsFontsUnderWindows = true;

            // Create a new PDF document.
            PdfDocument document = new PdfDocument();

            document.Info.Title = "Created with PDFsharp";
            document.Info.Subject = "Just a simple Hello-World program.";

            var dirMatrice = "./wwwroot/assets/pdf/";
            var nome_matrice = "ciclo_di_lavoro.pdf";
            var fullPathMatrice = dirMatrice + nome_matrice;

            foreach (string quadro in filePdf)
            {

                QuadroCicloLavoro q = this.estrapolaQuadro(quadro);

                document.Info.Title = q.nome_commessa;

                XFont font = null;
                XGraphics gfx = null;
                XImage image = null;

                this.pag_1(document, font, gfx, image, dirMatrice, q);
                this.pag_2(document, font, gfx, image, dirMatrice, q);

                switch (q.azienda)
                {
                    case 1:
                    case 2:
                        this.pag_3(document, font, gfx, image, dirMatrice, q);
                        this.pag_other(document, font, gfx, image, dirMatrice, q);
                        break;

                    case 5:
                        this.pag_3_cabinati(document, font, gfx, image, dirMatrice, q);
                        this.pag_other_cabinati(document, font, gfx, image, dirMatrice, q);
                        break;

                    default: break;

                }

                this.pag_fragile(document, font, gfx, image, dirMatrice, q);
            }


            /*
                     //https://stackoverflow.com/questions/22724607/pdfsharp-word-wrap
         

                     */



            // Save the document...

            var filename = PdfFileUtility.GetTempPdfFileName("square");
            var dir = "./wwwroot/assets/temp/";
            var dirView = "/assets/temp/";

            if (!Directory.Exists(dir))
            {
                Directory.CreateDirectory(dir);
            }

            document.Save(dir + filename);


            // ...and start a viewer.
            //PdfFileUtility.ShowDocument(dir + filename);
            return Json(new PdfModel() { quadro = dirView + filename });
        }


        public JsonResult PdfDelete([FromBody] FilePdf filePdf)
        {
            string file = $"wwwroot{filePdf.quadro[0]}";
            System.IO.File.Delete(file);
            return Json(filePdf);
        }

        [HttpGet]
        public QuadroCicloLavoro estrapolaQuadro(string quadro)
        {
            string readText = System.IO.File.ReadAllText("wwwroot/assets/files/query_estrapola_quadro.sql");

            string query = readText.Replace("@quadro@", quadro);
            List<QuadroCicloLavoro> q = DatabaseController.SELECT_GET_LIST<QuadroCicloLavoro>(query);
            return q[0];
        }


        private void scriviSuPdf(XGraphics gfx, XFont font, string testo, double x, double y, double w = 0, double h = 0, bool isCenter = false)
        {

            w = w == 0 ? gfx.PageSize.Width : w;
            h = h == 0 ? gfx.PageSize.Height : h;


            var tf = new XTextFormatter(gfx);
            var rect = new XRect(XUnit.FromMillimeter(x), XUnit.FromMillimeter(y), XUnit.FromMillimeter(w), XUnit.FromMillimeter(h));

            XPen xpen = new XPen(XColors.Navy, 0.4);

            // gfx.DrawRectangle(xpen, rect);

            if (isCenter)
            {
                tf.Alignment = XParagraphAlignment.Center;
            }

            tf.DrawString(testo
                , font
                , XBrushes.Black,
                rect
                , XStringFormats.TopLeft);
        }


        private void pag_1(PdfDocument document, XFont font, XGraphics gfx, XImage image, string dirMatrice, QuadroCicloLavoro q)
        {
            // Create an empty page in this document.
            PdfPage page = document.AddPage();

            //page.Size = PageSize.A4;
            string nome_matrice = "ciclo_di_lavoro_p_01.pdf";
            string fullPathMatrice = dirMatrice + nome_matrice;

            // Get an XGraphics object for drawing on this page.
            gfx = XGraphics.FromPdfPage(page);
            image = XImage.FromFile(fullPathMatrice);

            // Draw two lines with a red default pen.
            var width = page.Width.Point;
            var height = page.Height.Point;

            // Create a font.
            //font = new XFont("Arial", 20, XFontStyleEx.BoldItalic);
            font = new XFont("Arial", 11, XFontStyleEx.Regular);

            gfx.DrawImage(image, 0, 0, width, height); // sfondo

            XFont fontMrc = new XFont("Arial", 11, XFontStyleEx.Bold);
            this.scriviSuPdf(gfx, fontMrc, $"{q.mrc}/{q.indice_quadro}", 165, 20.5); // mrc
            this.scriviSuPdf(gfx, fontMrc, $"{this.odl(q)}", 160, 50.5); // mrc


            this.scriviSuPdf(gfx, fontMrc, $"{q.offerta}{q.indice_commessa}-{q.anno.Substring(2, 2)}", 38, 50.5); // offerta

            XFont fontCliente = new XFont("Arial", 10, XFontStyleEx.Regular);
            this.scriviSuPdf(gfx, fontCliente, $"{q.nome_su_ciclo_lavoro}\n({q.nome_commessa})", 32, 39, 100, 10); // cliente

            XFont fontDenominazioneQuadro = new XFont("Arial", 10, XFontStyleEx.Bold);
            this.scriviSuPdf(gfx, fontDenominazioneQuadro, $"{q.nome_quadro}", 65, 195.5, 100, 10); // denominazione quadro



            DateTime localDate = DateTime.Now;
            string nowDate = localDate.ToString("dd/MM/yyyy");

            this.scriviSuPdf(gfx, font, q.data_ciclo_lavoro.Split(' ')[0], 14, 259);
            this.scriviSuPdf(gfx, font, q.data_ciclo_lavoro.Split(' ')[0], 60, 259);
            this.scriviSuPdf(gfx, font, q.data_ciclo_lavoro.Split(' ')[0], 106, 259);
            this.scriviSuPdf(gfx, font, q.data_ciclo_lavoro.Split(' ')[0], 152, 259);

            this.scriviSuPdf(gfx, font, q.data_ciclo_lavoro.Split(' ')[0], 14, 275.5);
            this.scriviSuPdf(gfx, font, q.data_ciclo_lavoro.Split(' ')[0], 60, 275.5);
            this.scriviSuPdf(gfx, font, q.data_ciclo_lavoro.Split(' ')[0], 106, 275.5);
            this.scriviSuPdf(gfx, font, q.data_ciclo_lavoro.Split(' ')[0], 152, 275.5);

        }

        private void pag_2(PdfDocument document, XFont font, XGraphics gfx, XImage image, string dirMatrice, QuadroCicloLavoro q)
        {
            PdfPage page = document.AddPage();

            //page.Size = PageSize.A4;
            string nome_matrice = "ciclo_di_lavoro_p_02.pdf";
            string fullPathMatrice = dirMatrice + nome_matrice;

            // Get an XGraphics object for drawing on this page.
            gfx = XGraphics.FromPdfPage(page);
            image = XImage.FromFile(fullPathMatrice);

            // Draw two lines with a red default pen.
            var width = page.Width.Point;
            var height = page.Height.Point;

            // Create a font.
            //font = new XFont("Arial", 20, XFontStyleEx.BoldItalic);
            font = new XFont("Arial", 11, XFontStyleEx.Regular);

            gfx.DrawImage(image, 0, 0, width, height); // sfondo


            XFont fontMrc = new XFont("Arial", 10, XFontStyleEx.Bold);
            this.scriviSuPdf(gfx, fontMrc, $"{q.data_ciclo_lavoro.Split(' ')[0]}", 165, 14); // data
            this.scriviSuPdf(gfx, fontMrc, $"{q.offerta}{q.indice_commessa}-{q.anno.Substring(2, 2)}", 173, 20); // offerta
        }

        private void pag_3(PdfDocument document, XFont font, XGraphics gfx, XImage image, string dirMatrice, QuadroCicloLavoro q)
        {
            PdfPage page = document.AddPage();

            //page.Size = PageSize.A4;
            string nome_matrice = "ciclo_di_lavoro_p_03.pdf";
            string fullPathMatrice = dirMatrice + nome_matrice;

            // Get an XGraphics object for drawing on this page.
            gfx = XGraphics.FromPdfPage(page);
            image = XImage.FromFile(fullPathMatrice);

            // Draw two lines with a red default pen.
            var width = page.Width.Point;
            var height = page.Height.Point;

            // Create a font.
            //font = new XFont("Arial", 20, XFontStyleEx.BoldItalic);
            font = new XFont("Arial", 11, XFontStyleEx.Regular);

            gfx.DrawImage(image, 0, 0, width, height); // sfondo

            if (q.num_preventivo != "")
            {
                GlobalFontSettings.UseWindowsFontsUnderWsl2 = true;

                double xRect = 135;
                double yRect = 5;
                double xText = 137;
                double yText = 8;

                XFont fontMrc = new XFont("Arial", 16, XFontStyleEx.Bold);
                var pens = new XPen(XColors.Black, 1);
                gfx.DrawRectangle(pens, XUnit.FromMillimeter(xRect), XUnit.FromMillimeter(yRect), XUnit.FromMillimeter(70), XUnit.FromMillimeter(12));
                this.scriviSuPdf(gfx, fontMrc, $"n. ordine: {q.num_preventivo}", xText, yText); // preventivo

                gfx.DrawRectangle(pens, XUnit.FromMillimeter(xRect), XUnit.FromMillimeter(yRect + 16), XUnit.FromMillimeter(70), XUnit.FromMillimeter(12));
                this.scriviSuPdf(gfx, fontMrc, $"commessa: {q.anno.Substring(2)}/{q.commessa_bticino}", xText, yText + 16); // preventivo
            }

            //font= new XFont("Arial", 11, XFontStyleEx.Bold);

            this.scriviSuPdf(gfx, font, q.nome_su_ciclo_lavoro, 65, 53.5);

            this.scriviSuPdf(gfx, font, q.nome_commessa, 39.5, 58.5);

            this.scriviSuPdf(gfx, font, q.nome_quadro, 105, 58.5);

            this.scriviSuPdf(gfx, font, this.odl(q), 171, 58.5);


            // mancano note



            font = new XFont("Arial", 11, XFontStyleEx.Bold);
            List<string> note = new List<string>();
            int yInit = 251;
            int deltaY = 5;
            if (q.note_quadro != "")
            {
                note.Add(q.note_quadro);
            }

            note.Add(q.note_commessa);

            note.ForEach(i =>
            {
                this.scriviSuPdf(gfx, font, i, 8, yInit);
                yInit += deltaY;
            });




            this.scriviSuPdf(gfx, font, q.operatore, 30, 280);

            //var pens = new XPen(XColors.Navy, Math.PI);

            //gfx.DrawRectangle(pens, 10, 0, 100, 60);
            //gfx.DrawRectangle(XBrushes.DarkOrange, 130, 0, 100, 60);
            //gfx.DrawRectangle(pens, XBrushes.DarkOrange, 10, 80, 100, 60);
            //gfx.DrawRectangle(pens, XBrushes.DarkOrange, 150, 80, 60, 60);

        }


        private void pag_3_cabinati(PdfDocument document, XFont font, XGraphics gfx, XImage image, string dirMatrice, QuadroCicloLavoro q)
        {
            PdfPage page = document.AddPage();

            //page.Size = PageSize.A4;
            string nome_matrice = "ciclo_di_lavoro_p_03_cabinati.pdf";
            string fullPathMatrice = dirMatrice + nome_matrice;

            // Get an XGraphics object for drawing on this page.
            gfx = XGraphics.FromPdfPage(page);
            image = XImage.FromFile(fullPathMatrice);

            // Draw two lines with a red default pen.
            var width = page.Width.Point;
            var height = page.Height.Point;

            // Create a font.
            //font = new XFont("Arial", 20, XFontStyleEx.BoldItalic);
            font = new XFont("Arial", 11, XFontStyleEx.Regular);

            gfx.DrawImage(image, 0, 0, width, height); // sfondo

            if (q.num_preventivo != "")
            {
                GlobalFontSettings.UseWindowsFontsUnderWsl2 = true;

                double xRect = 135;
                double yRect = 5;
                double xText = 137;
                double yText = 8;

                XFont fontMrc = new XFont("Arial", 16, XFontStyleEx.Bold);
                var pens = new XPen(XColors.Black, 1);
                gfx.DrawRectangle(pens, XUnit.FromMillimeter(xRect), XUnit.FromMillimeter(yRect), XUnit.FromMillimeter(70), XUnit.FromMillimeter(12));
                this.scriviSuPdf(gfx, fontMrc, $"n. ordine: {q.num_preventivo}", xText, yText); // preventivo

                gfx.DrawRectangle(pens, XUnit.FromMillimeter(xRect), XUnit.FromMillimeter(yRect + 16), XUnit.FromMillimeter(70), XUnit.FromMillimeter(12));
                this.scriviSuPdf(gfx, fontMrc, $"commessa: {q.anno.Substring(2)}/{q.commessa_bticino}", xText, yText + 16); // preventivo
            }

            //font= new XFont("Arial", 11, XFontStyleEx.Bold);

            this.scriviSuPdf(gfx, font, q.nome_su_ciclo_lavoro, 65, 49.5);

            this.scriviSuPdf(gfx, font, q.nome_commessa, 36, 56);

            this.scriviSuPdf(gfx, font, q.nome_quadro, 106.5, 56);

            this.scriviSuPdf(gfx, font, this.odl(q), 176, 56);

            font = new XFont("Arial", 11, XFontStyleEx.Bold);
            List<string> note = new List<string>();
            int yInit = 158;
            int deltaY = 5;
            if (q.note_quadro != "")
            {
                note.Add(q.note_quadro);
            }

            note.Add(q.note_commessa);

            note.ForEach(i =>
            {
                this.scriviSuPdf(gfx, font, i, 8, yInit);
                yInit += deltaY;
            });

            //this.scriviSuPdf(gfx, font, q.note_commessa, 8, 158);
            //this.scriviSuPdf(gfx, font, q.note_commessa, 8, 163);

            this.scriviSuPdf(gfx, font, q.operatore, 35, 179.5);

        }


        private void pag_other_cabinati(PdfDocument document, XFont font, XGraphics gfx, XImage image, string dirMatrice, QuadroCicloLavoro q)
        {

            List<string> fileCabinati = new List<string>();
            fileCabinati.Add("ciclo_di_lavoro_p_04_cabinati.pdf");
            fileCabinati.Add("ciclo_di_lavoro_p_05_cabinati.pdf");
            fileCabinati.Add("ciclo_di_lavoro_p_lista_materiali.pdf");

            fileCabinati.ForEach(name =>
            {
                PdfPage page = document.AddPage();

                string nome_matrice = name;
                string fullPathMatrice = dirMatrice + nome_matrice;

                // Get an XGraphics object for drawing on this page.
                gfx = XGraphics.FromPdfPage(page);
                image = XImage.FromFile(fullPathMatrice);

                // Draw two lines with a red default pen.
                var width = page.Width.Point;
                var height = page.Height.Point;

                // Create a font.
                //font = new XFont("Arial", 20, XFontStyleEx.BoldItalic);
                font = new XFont("Arial", 11, XFontStyleEx.Regular);

                gfx.DrawImage(image, 0, 0, width, height); // sfondo

            });


        }

        private void pag_other(PdfDocument document, XFont font, XGraphics gfx, XImage image, string dirMatrice, QuadroCicloLavoro q)
        {

            List<string> fileCabinati = new List<string>();
            fileCabinati.Add("ciclo_di_lavoro_p_04.pdf");
            fileCabinati.Add("ciclo_di_lavoro_p_05.pdf");
            fileCabinati.Add("ciclo_di_lavoro_p_06.pdf");
            fileCabinati.Add("ciclo_di_lavoro_p_07.pdf");
            fileCabinati.Add("ciclo_di_lavoro_p_lista_materiali.pdf");

            fileCabinati.ForEach(name =>
            {
                PdfPage page = document.AddPage();

                string nome_matrice = name;
                string fullPathMatrice = dirMatrice + nome_matrice;

                // Get an XGraphics object for drawing on this page.
                gfx = XGraphics.FromPdfPage(page);
                image = XImage.FromFile(fullPathMatrice);

                // Draw two lines with a red default pen.
                var width = page.Width.Point;
                var height = page.Height.Point;

                // Create a font.
                //font = new XFont("Arial", 20, XFontStyleEx.BoldItalic);
                font = new XFont("Arial", 11, XFontStyleEx.Regular);

                gfx.DrawImage(image, 0, 0, width, height); // sfondo

            });


        }

        private void pag_fragile(PdfDocument document, XFont font, XGraphics gfx, XImage image, string dirMatrice, QuadroCicloLavoro q)
        {

            List<string> fileCabinati = new List<string>();
            fileCabinati.Add("fragile_bticino.pdf");
            fileCabinati.Add("fragile_secsun.pdf");

            string name = string.Empty;

            switch (q.azienda)
            {
                case 1:
                    name = fileCabinati[0];
                    break;
                case 2:
                case 5:
                    name = fileCabinati[1];
                    break;
            }



            PdfPage page = document.AddPage();

            page.Orientation = PdfSharp.PageOrientation.Landscape;

            string nome_matrice = name;
            string fullPathMatrice = dirMatrice + nome_matrice;

            // Get an XGraphics object for drawing on this page.
            gfx = XGraphics.FromPdfPage(page);
            image = XImage.FromFile(fullPathMatrice);

            // Draw two lines with a red default pen.
            var width = page.Width.Point;
            var height = page.Height.Point;

            // Create a font.
            //font = new XFont("Arial", 20, XFontStyleEx.BoldItalic);


            gfx.DrawImage(image, 0, 0, width, height); // sfondo

            font = new XFont("Arial", 60, XFontStyleEx.Bold);
            this.scriviSuPdf(gfx, font, $"{this.odl(q)}", 0, 70, w: 297,h:18, isCenter: true);

            font = new XFont("Arial", 45, XFontStyleEx.Regular);
            this.scriviSuPdf(gfx, font, q.nome_quadro, 0, 98, w: 297,h:55, isCenter: true);




            if (q.identificativo_quadro != string.Empty)
            {
                font = new XFont("Arial", 30, XFontStyleEx.Regular);
                this.scriviSuPdf(gfx, font, $"({q.identificativo_quadro})", 0, 135, w: 297,h:11 ,isCenter: true);
            }

            font = new XFont("Arial", 50, XFontStyleEx.Bold);
            string nomeCommessa = this.NomeCommessaFragile(q.azienda, q.nome_commessa);
            this.scriviSuPdf(gfx, font, $"-{nomeCommessa}-", 0, 148, w: 297, isCenter: true);



            font = new XFont("Arial", 25, XFontStyleEx.Bold);
            this.scriviSuPdf(gfx, font, q.note_commessa, 0, 190, w: 297,h:20, isCenter: true);

        }



        private string odl(QuadroCicloLavoro q)
        {
            string odl = string.Empty;
            switch (q.azienda)
            {
                case 1:
                    odl = q.odl;
                    break;
                case 2:
                case 3:
                case 5:
                    odl = $"QV{q.matricola_commessa:00}/{q.quadro_commessa:00}-{q.anno.Substring(2)}";
                    break;
            }
            return odl;
        }


        private string NomeCommessaFragile(int azienda, string nomeCommessa)
        {
            string res = string.Empty;
            nomeCommessa = nomeCommessa.ToUpper();
            res = nomeCommessa.Trim();

            if (azienda == 2)
            {
                string temp = string.Empty;
                temp = nomeCommessa.Replace(" ", "").ToUpper();
                int indice = temp.IndexOf("CONTACT-");
                if (indice == 0)
                {
                    int firstContact = nomeCommessa.IndexOf("CONTACT"); // prima occorrenza di "-"
                    int firstMinus = nomeCommessa.IndexOf("-"); // prima occorrenza di "-"

                    //string s = new string(' ', firstMinus+1);

                    System.Text.StringBuilder sb = new System.Text.StringBuilder(nomeCommessa);

                    for (int i = 0; i <= firstMinus; i++)
                    {
                        sb[i] = ' ';
                    }

                    nomeCommessa=sb.ToString().Trim();

                    res = nomeCommessa;
                }

            }


            return res;
        }

        public string _SplitPage()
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
    }




    public class UserModel
    {
        public int Id { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public int Age { get; set; }
    }

    public class PdfModel
    {
        public string quadro { get; set; }
    }
}
