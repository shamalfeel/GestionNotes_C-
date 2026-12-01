namespace Projet1.view;

using Projet1.dto;
using System.Collections.Generic;

public class NoteView
{
    // Use case 3 : saisir une note
    public static NoteDto SaisirNote()
    {
        Console.WriteLine("\n===== AJOUTER UNE NOTE =====");

        Console.Write("Matricule de l'étudiant : ");
        string matricule = Console.ReadLine() ?? "";

        double valeur;

        while (true)
        {
            Console.Write("Valeur de la note : ");

            if (double.TryParse(Console.ReadLine(), out valeur))
            {
                break;
            }

            Console.WriteLine("Veuillez saisir un nombre valide.");
        }

        return new NoteDto(matricule, valeur);
    }

    // Use case 4 : afficher les notes
    public static void AfficherNotes(List<NoteDto> notes)
    {
        Console.WriteLine("\n===== LISTE DES NOTES =====");

        if (notes.Count == 0)
        {
            Console.WriteLine("Aucune note enregistrée.");
            return;
        }

        foreach (NoteDto n in notes)
        {
            Console.WriteLine("-------------------------");
            Console.WriteLine($"Matricule : {n.Matricule}");
            Console.WriteLine($"Etudiant  : {n.Prenom} {n.Nom}");
            Console.WriteLine($"Note      : {n.Valeur}");
        }

        Console.WriteLine("-------------------------");
    }
}