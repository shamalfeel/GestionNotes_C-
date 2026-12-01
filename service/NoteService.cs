namespace Projet1.service;

using Projet1.entity;
using Projet1.repository;
using Projet1.dto;
using System.Collections.Generic;

class NoteService
{
    private NoteRepository erp;

    private static NoteService instance = null;

    private NoteService(NoteRepository erp)
    {
        this.erp = erp;
    }

    public static NoteService GetInstance(NoteRepository erp)
    {
        if (instance == null)
        {
            instance = new NoteService(erp);
        }

        return instance;
    }

    // Ajouter une note à un étudiant
    public bool AjouterNote(NoteDto dto)
    {
        List<Etudiant> etudiants = erp.Afficher();

        Etudiant etudiant = null;

        foreach (Etudiant e in etudiants)
        {
            if (e.matricule == dto.Matricule)
            {
                etudiant = e;
                break;
            }
        }

        if (etudiant == null)
        {
            return false;
        }

        erp.AjouterNote(dto.Valeur, etudiant);

        return true;
    }

    // Afficher toutes les notes
    public List<NoteDto> AfficherNotes()
    {
        List<Etudiant> etudiants = erp.Afficher();

        List<NoteDto> resultats = new List<NoteDto>();

        foreach (Etudiant e in etudiants)
        {
            foreach (double note in e.notes)
            {
                NoteDto dto = new NoteDto(e.matricule, note);

                dto.Nom = e.nom;
                dto.Prenom = e.prenom;

                resultats.Add(dto);
            }
        }

        return resultats;
    }
}