using GestionNotes.Models;

namespace GestionNotes.Interfaces
{
    public interface IEtudiantService
    {
        void AjouterEtudiant(Etudiant etudiant);

        void AjouterNote(string matricule, double note);

        List<Etudiant> ListerEtudiants();

        Etudiant? RechercherEtudiant(string matricule);

        string GenererMatricule();
    }
}