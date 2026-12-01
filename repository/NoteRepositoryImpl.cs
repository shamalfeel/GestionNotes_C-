namespace Projet1.repository;

using Projet1.database;
using Projet1.entity;
using System.Collections.Generic;

class NoteRepositoryImpl : NoteRepository
{
    private Idatabase<Etudiant> db;

    private static NoteRepositoryImpl instance = null;

    private NoteRepositoryImpl(Idatabase<Etudiant> db)
    {
        this.db = db;
    }

    public static NoteRepositoryImpl GetInstance(Idatabase<Etudiant> db)
    {
        if (instance == null)
        {
            instance = new NoteRepositoryImpl(db);
        }

        return instance;
    }

    public void AjouterNote(double note, Etudiant etudiant)
    {
        db.AddElementToList(note, etudiant);
    }

    public List<Etudiant> Afficher()
    {
        return db.Select();
    }
}