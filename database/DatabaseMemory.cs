namespace Projet1.database;
using System.Collections.Generic;

using Projet1.entity;

class DatabaseMemory : Idatabase<Etudiant>
{
    private  List<Etudiant> etudiants=new List<Etudiant>();
    
    
    public void Insert(Etudiant objet)
    {   
        etudiants.Add(objet);
    }
    public List<Etudiant> Select()
    {
        return etudiants;
    }
    public void AddElementToList(double n,Etudiant objet)
    {
        objet.notes.Add(n);
    }
//Singleton(Design pattern)
    private static DatabaseMemory instance =null;

    private DatabaseMemory()
    {
        
    }
    
    public static DatabaseMemory GetInstance()
    {
        if (instance == null)
        {
            instance=new DatabaseMemory();
        }
        return instance;
    }
}