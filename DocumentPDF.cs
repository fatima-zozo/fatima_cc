using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace testbib
{
    class DocumentPDF : Document
    {
        public double TailleEnMo { get; set; }
        public DocumentPDF(string titre, string auteur, int annee, double taille)
        : base(titre, auteur, annee)
        {
            TailleEnMo = taille;
        }
        public override void AfficherDetails()
        {
            Console.WriteLine($"[PDF] {Titre} - {Auteur} ({Annee}) - {TailleEnMo} Mo - ID={Id}");
        }
    }
}
