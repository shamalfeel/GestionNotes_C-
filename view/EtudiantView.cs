namespace Projet1.view;

using Projet1.dto;
using System.Collections.Generic;

public class EtudiantView
{
    public static EtudiantDto SaisirEtudiant()
    {
        Console.WriteLine("\n===== AJOUTER UN ETUDIANT =====");

        Console.Write("Matricule : ");
        string matricule = Console.ReadLine() ?? "";

        Console.Write("Nom : ");
        string nom = Console.ReadLine() ?? "";

        Console.Write("Prenom : ");
        string prenom = Console.ReadLine() ?? "";

        return new EtudiantDto(matricule, nom, prenom);
    }

    // Use case 2 : afficher les étudiants
    public static void AfficherEtudiants(List<EtudiantDto> etudiants)
    {
        Console.WriteLine("\n===== LISTE DES ETUDIANTS =====");

        if (etudiants.Count == 0)
        {
            Console.WriteLine("Aucun étudiant enregistré.");
            return;
        }

        foreach (EtudiantDto e in etudiants)
        {
            Console.WriteLine("-------------------------");
            Console.WriteLine($"Matricule : {e.Matricule}");
            Console.WriteLine($"Nom       : {e.Nom}");
            Console.WriteLine($"Prenom    : {e.Prenom}");
        }

        Console.WriteLine("-------------------------");
    }
}