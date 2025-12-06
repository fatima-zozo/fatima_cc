using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace testbib
{
    class Magazine : Document
    {
        public int Numero { get; set; }
        public Magazine(string titre, string auteur, int annee, int numero)
        : base(titre, auteur, annee)
        {
            Numero = numero;
        }
        public override void AfficherDetails()
        {
            Console.WriteLine($"[MAGAZINE] {Titre} - {Auteur} ({Annee}) - Numéro {Numero} - ID={Id}");
        }
    }
}
