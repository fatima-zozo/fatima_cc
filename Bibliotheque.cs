using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using testbib;
namespace testbib
{
    class Bibliotheque
    {
        private readonly List<Document> documents = new List<Document>();
        public void AjouterDocument(Document d)
        {
            documents.Add(d);
        }
        public void SupprimerDocument(Guid id)
        {
            var doc = documents.FirstOrDefault(d => d.Id == id);
            if (!(doc is null))
            {
                documents.Remove(doc);
            }
            else
            {
                throw new DocumentNonTrouveException("Document introuvable !");
            }
        }
        public List<Document> Rechercher(string motCle)
        {
            var results = documents.Where(d =>
                d.Titre.IndexOf(motCle, StringComparison.OrdinalIgnoreCase) >= 0 ||
                d.Auteur.IndexOf(motCle, StringComparison.OrdinalIgnoreCase) >= 0
            ).ToList();
            if (results.Count == 0)
                throw new DocumentNonTrouveException("Aucun document trouvé !");
            return results;
        }
        public void AfficherTous()
        {
            if (documents.Count == 0)
            {
                Console.WriteLine("La bibliothèque est vide.");
                return;
            }
            foreach (var d in documents)
                d.AfficherDetails();
        }
        public void Sauvegarder(string chemin)
        {
            using (FileStream fs = new FileStream(chemin, FileMode.Create))
            using (StreamWriter sw = new StreamWriter(fs))
            {
                foreach (var d in documents)
                {
                    if (d is Livre l)
                        sw.WriteLine($"LIVRE;{l.Id};{Escape(l.Titre)};{Escape(l.Auteur)};{l.Annee};{l.NombrePages}");
                    else if (d is Magazine m)
                        sw.WriteLine($"MAGAZINE;{m.Id};{Escape(m.Titre)};{Escape(m.Auteur)};{m.Annee};{m.Numero}");
                    else if (d is DocumentPDF p)
                        sw.WriteLine($"PDF;{p.Id};{Escape(p.Titre)};{Escape(p.Auteur)};{p.Annee};{p.TailleEnMo}");
                }
            }
        }
        private string Escape(string s)
        {
            return s.Replace(";", ",");
        }
        public void Charger(string chemin)
        {
            if (!File.Exists(chemin))
                throw new FileNotFoundException("Fichier introuvable !");
            documents.Clear();
            using (FileStream fs = new FileStream(chemin, FileMode.Open))
            using (StreamReader sr = new StreamReader(fs))
            {
                string line;
                int ln = 0;
                while ((line = sr.ReadLine()) != null)
                {
                    ln++;
                    var parts = line.Split(';');
                    if (parts.Length < 6) throw new FormatException($"Format incorrect à la ligne {ln} !");
                    string type = parts[0];
                    Guid id = Guid.Parse(parts[1]);
                    string titre = parts[2];
                    string auteur = parts[3];
                    int annee = int.Parse(parts[4]);
                    Document doc;
                    switch (type)
                    {
                        case "LIVRE":
                            doc = new Livre(titre, auteur, annee, int.Parse(parts[5]));
                            break;
                        case "MAGAZINE":
                            doc = new Magazine(titre, auteur, annee, int.Parse(parts[5]));
                            break;
                        case "PDF":
                            doc = new DocumentPDF(titre, auteur, annee, double.Parse(parts[5]));
                            break;
                        default:
                            throw new FormatException($"Type de document inconnu à la ligne {ln} : {type}");
                    }
                    doc.Id = id;
                    documents.Add(doc);
                }
            }
        }
    }
}