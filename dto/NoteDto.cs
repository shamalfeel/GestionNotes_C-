namespace Projet1.dto;

public class NoteDto
{
    public string Matricule { get; set; }
    public string Nom { get; set; }
    public string Prenom { get; set; }
    public double Valeur { get; set; }

    public NoteDto(string matricule, double valeur)
    {
        Matricule = matricule;
        Valeur = valeur;
        Nom = "";
        Prenom = "";
    }
}