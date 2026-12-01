namespace Projet1.dto;
using Projet1.entity;
public class EtudiantDto
{
    public string Matricule { get; set;}
    public string Nom { get; set; }
    public string Prenom { get; set; }

    public EtudiantDto(string matricule, string nom, string prenom)
    {
        Matricule = matricule;
        Nom = nom;
        Prenom = prenom;
    }
   
}