namespace Projet1;

using Projet1.service;
using Projet1.factory;
using Projet1.view;
using Projet1.dto;

internal class Program
{
    static void Main(string[] args)
    {
        // Création des services à travers les Factory
        EtudiantService etudiantService =
            ServiceFactory.CreateEtudiantService();

        NoteService noteService =
            ServiceFactory.CreateNoteService();

        int choix;

        do
        {
            Console.WriteLine("\n===== GESTION DES NOTES =====");
            Console.WriteLine("1. Ajouter un étudiant");
            Console.WriteLine("2. Afficher les étudiants");
            Console.WriteLine("3. Ajouter une note");
            Console.WriteLine("4. Afficher les notes");
            Console.WriteLine("0. Quitter");

            Console.Write("Votre choix : ");

            if (!int.TryParse(Console.ReadLine(), out choix))
            {
                choix = -1;
            }

            switch (choix)
            {
                case 1:
                {
                    // View : saisir les informations
                    EtudiantDto dto = EtudiantView.SaisirEtudiant();

                    // Service : traiter les informations
                    etudiantService.AjouterEtudiant(dto);

                    Console.WriteLine("Etudiant ajouté avec succès !");
                    break;
                }

                case 2:
                {
                    // Service : récupérer les DTO
                    var etudiants = etudiantService.AfficherEtudiant();

                    // View : afficher les DTO
                    EtudiantView.AfficherEtudiants(etudiants);

                    break;
                }

                case 3:
                {
                    // View : saisir la note
                    NoteDto dto = NoteView.SaisirNote();

                    // Service : traiter l'ajout
                    bool resultat = noteService.AjouterNote(dto);

                    if (resultat)
                    {
                        Console.WriteLine("Note ajoutée avec succès !");
                    }
                    else
                    {
                        Console.WriteLine("Etudiant introuvable !");
                    }

                    break;
                }

                case 4:
                {
                    // Service : récupérer les notes
                    var notes = noteService.AfficherNotes();

                    // View : afficher les notes
                    NoteView.AfficherNotes(notes);

                    break;
                }

                case 0:
                    Console.WriteLine("Au revoir !");
                    break;

                default:
                    Console.WriteLine("Choix invalide !");
                    break;
            }

        } while (choix != 0);
    }
}