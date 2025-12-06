using System;
using testbib;
namespace testbib
{
    class Program
    {
        static void Main()
        {
            Bibliotheque biblio = new Bibliotheque();
            int choix;
            do
            {
                Console.WriteLine("\n===== MENU =====");
                Console.WriteLine("1. Ajouter document");
                Console.WriteLine("2. Afficher tous");
                Console.WriteLine("3. Rechercher");
                Console.WriteLine("4. Supprimer");
                Console.WriteLine("5. Sauvegarder");
                Console.WriteLine("6. Charger");
                Console.WriteLine("7. Quitter");
                Console.Write("Choix: ");
                var line = Console.ReadLine();
                if (!int.TryParse(line, out choix)) { Console.WriteLine("Choix invalide"); continue; }
                try
                {
                    switch (choix)
                    {
                        case 1:
                            Helper.Ajouter(biblio);
                            break;
                        case 2:
                            biblio.AfficherTous();
                            break;
                        case 3:
                            Console.Write("Mot clé : ");
                            var mot = Console.ReadLine() ?? string.Empty;
                            var list = biblio.Rechercher(mot);
                            foreach (var d in list) d.AfficherDetails();
                            break;
                        case 4:
                            Console.Write("ID du document : ");
                            var idStr = Console.ReadLine();
                            if (Guid.TryParse(idStr, out Guid id))
                            {
                                biblio.SupprimerDocument(id);
                                Console.WriteLine("Suppression réussie.");
                            }
                            else
                                Console.WriteLine("GUID invalide.");
                            break;
                        case 5:
                            Console.Write("Chemin fichier (ou Entrée pour bibliotheque.txt): ");
                            var chemin = Console.ReadLine();
                            if (string.IsNullOrWhiteSpace(chemin)) chemin = "bibliotheque.txt";
                            biblio.Sauvegarder(chemin);
                            Console.WriteLine("Sauvegarde OK.");
                            break;
                        case 6:
                            Console.Write("Chemin fichier (ou Entrée pour bibliotheque.txt): ");
                            var chemin2 = Console.ReadLine();
                            if (string.IsNullOrWhiteSpace(chemin2)) chemin2 = "bibliotheque.txt";
                            biblio.Charger(chemin2);
                            Console.WriteLine("Chargement OK.");
                            break;
                    }
                }
                catch (DocumentNonTrouveException dnte)
                {
                    Console.WriteLine("Erreur: " + dnte.Message);
                }
                catch (System.IO.FileNotFoundException fnf)
                {
                    Console.WriteLine("Fichier non trouvé: " + fnf.Message);
                }
                catch (FormatException fe)
                {
                    Console.WriteLine("Format de données invalide: " + fe.Message);
                }
                catch (Exception ex)
                {
                    Console.WriteLine("Erreur inattendue: " + ex.Message);
                }
            } while (choix != 7);
            Console.WriteLine("Au revoir !");
        }
    }
    static class Helper
    {
        public static void Ajouter(Bibliotheque b)
        {
            Console.WriteLine("1. Livre 2. Magazine 3. PDF");
            var tline = Console.ReadLine();
            if (!int.TryParse(tline, out int t) || t < 1 || t > 3) { Console.WriteLine("Type invalide"); return; }
            Console.Write("Titre : "); string titre = Console.ReadLine() ?? string.Empty;
            Console.Write("Auteur : "); string auteur = Console.ReadLine() ?? string.Empty;
            Console.Write("Année : ");
            if (!int.TryParse(Console.ReadLine(), out int annee))
            {
                Console.WriteLine("Année invalide");
                return;
            }
            if (t == 1)
            {
                Console.Write("Nombre pages : ");
                if (!int.TryParse(Console.ReadLine(), out int p))
                {
                    Console.WriteLine("Nombre de pages invalide");
                    return;
                }
                b.AjouterDocument(new Livre(titre, auteur, annee, p));
            }
            else if (t == 2)
            {
                Console.Write("Numéro : ");
                if (!int.TryParse(Console.ReadLine(), out int n))
                {
                    Console.WriteLine("Numéro invalide");
                    return;
                }
                b.AjouterDocument(new Magazine(titre, auteur, annee, n));
            }
            else
            {
                Console.Write("Taille en Mo : ");
                if (!double.TryParse(Console.ReadLine(), out double s))
                {
                    Console.WriteLine("Taille invalide");
                }
                b.AjouterDocument(new DocumentPDF(titre, auteur, annee, s));
            }
            Console.WriteLine("Document ajouté.");
        }
    }
}