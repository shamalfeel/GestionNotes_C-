namespace Projet1.repository;

using Projet1.database;
using Projet1.entity;
using System.Collections.Generic;

class EtudiantRepositoryImpl : EtudiantRepository
{
    private Idatabase<Etudiant> db;

    private static EtudiantRepositoryImpl instance = null;

    private EtudiantRepositoryImpl(Idatabase<Etudiant> db)
    {
        this.db = db;
    }

    public static EtudiantRepositoryImpl GetInstance(Idatabase<Etudiant> db)
    {
        if (instance == null)
        {
            instance = new EtudiantRepositoryImpl(db);
        }

        return instance;
    }

    public void Ajouter(Etudiant etudiant)
    {
        db.Insert(etudiant);
    }

    public List<Etudiant> Afficher()
    {
        return db.Select();
    }
}