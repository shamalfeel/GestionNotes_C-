namespace Projet1.entity;
using System.Collections.Generic;

    public class Etudiant
    {
        public string matricule { get; set; }
        public string nom { get; set; }
        public string prenom { get; set; }
        public List<double> notes { get; set; }

        public Etudiant(string? m, string? n, string? p)
        {
            matricule = m;
            nom = n;
            prenom = p;
            notes = new List<double>();
        }
    }
    
