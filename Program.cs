using System;
using System.Collections.Generic;

namespace GestionNotes
{
    class Program
    {
        static void Main(string[] args)
        {
             Program p = new Program();
           
            List<(string Matricule, string Nom, string Prenom, List<double> Notes)> etudiants= new List<(string Matricule, string Nom, string Prenom, List<double> Notes)>();

            int choix;

            do
            {
                Console.WriteLine("\n===== GESTION DES NOTES =====");
                Console.WriteLine("1. Ajouter un étudiant");
                Console.WriteLine("2. Afficher la liste des étudiants");
                Console.WriteLine("3. Ajouter une note à un étudiant");
                Console.WriteLine("4. Lister les notes d'un étudiant");
                Console.WriteLine("0. Quitter");

                Console.Write("Votre choix : ");

                if (!int.TryParse(Console.ReadLine(), out choix)) 
                {
                    choix = -1;
                }

                switch (choix)
                {
                    case 1:
                        Console.WriteLine("Ajouter un étudiant");
                        p.AjouterEtudiant(etudiants);
                        break;

                    case 2:
                        Console.WriteLine("Afficher la liste des étudiants");
                        p.AfficherEtudiants(etudiants);
                        break;

                    case 3:
                        Console.WriteLine("Ajouter une note");
                        p.AjouterNote(etudiants);
                        break;

                    case 4:
                        Console.WriteLine("Lister les notes");
                        p.AfficherNote(etudiants);
                        break;

                    case 0:
                        Console.WriteLine("Au revoir !");
                        break;

                    default:
                        Console.WriteLine("Choix invalide !"); 
                        break;
                }

            } while (choix != 0);
            

           
        }

        public void AjouterEtudiant(List<(string Matricule, string Nom, string Prenom, List<double> Notes)> etudiants)
            {   string? matricule = null;
                string? nom = null; 
                string? prenom = null;
                try
                    {
                    Console.Write("Matricule : ");
                     matricule = Console.ReadLine();

                    Console.Write("Nom : ");
                     nom = Console.ReadLine();

                    Console.Write("Prénom : ");
                     prenom = Console.ReadLine();
                        
                    }catch(Exception){Console.WriteLine("Erreur lors de la saisie des informations de l'étudiant.");}
                etudiants.Add((matricule, nom, prenom, new List<double>()));
                Console.WriteLine("Étudiant ajouté avec succès !");

            }

        public void AfficherEtudiants(List<(string Matricule, string Nom, string Prenom, List<double> Notes)> etudiants)
        {
            etudiants.ForEach(etudiant => Console.WriteLine($"{etudiant.Matricule} - {etudiant.Nom} {etudiant.Prenom} "));
        
        }
         public void AjouterNote(List<(string Matricule, string Nom, string Prenom, List<double> Notes)> etudiants)
        {
                try
                {
                    Console.Write("Matricule de l'étudiant : ");
                    string? matricule = Console.ReadLine();

                    var etudiant = etudiants.Find(e => e.Matricule == matricule);

                    if (etudiants.Exists(e => e.Matricule == matricule))
                    {
                        Console.Write("Saisir la note : ");

                        if (double.TryParse(Console.ReadLine(), out double note))
                        {
                            etudiant.Notes.Add(note);
                            Console.WriteLine("Note ajoutée avec succès !");
                        }
                        else
                        {
                            Console.WriteLine("Note invalide !");
                        }
                    }
                    else
                    {
                        Console.WriteLine("Étudiant introuvable !");
                    }
                }
                catch (Exception e)
                {
                    Console.WriteLine($"Une erreur est survenue : {e.Message}");
                }
                
        }

        public void AfficherNote(List<(string Matricule, string Nom, string Prenom, List<double> Notes)> etudiants)
        {
            etudiants.ForEach(etudiant =>Console.WriteLine($"{etudiant.Matricule}  : {string.Join(", ", etudiant.Notes)}"));
        }


}
}

