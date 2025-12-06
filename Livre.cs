using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace testbib
{
    class Livre : Document
    {
        public int NombrePages { get; set; }
        public Livre(string titre, string auteur, int annee, int nbPages)
        : base(titre, auteur, annee)
        {
            NombrePages = nbPages;
        }
        public override void AfficherDetails()
        {
            Console.WriteLine($"[LIVRE] {Titre} - {Auteur} ({Annee}) - {NombrePages} pages - ID={Id}");
        }
    }
}
