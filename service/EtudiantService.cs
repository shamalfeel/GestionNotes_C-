using GestionNotes.Models;
using GestionNotes.Interfaces;

namespace GestionNotes.Services
{
    public class EtudiantService : IEtudiantService
    {
        private List<Etudiant> etudiants = new List<Etudiant>();

        private int compteur = 1;

        public string GenererMatricule()
        {
            string matricule = $"ISM{compteur}";
            compteur++;

            return matricule;
        }

        public void AjouterEtudiant(Etudiant etudiant)
        {
            etudiants.Add(etudiant);
        }

        public void AjouterNote(string matricule, double note)
        {
            Etudiant? etudiant = RechercherEtudiant(matricule);

            if (etudiant != null)
            {
                etudiant.notes.Add(note);
            }
        }

        public Etudiant? RechercherEtudiant(string matricule)
        {
            return etudiants.Find(e => e.matricule == matricule);
        }

        public List<Etudiant> ListerEtudiants()
        {
            return etudiants;
        }
    }
}