namespace Projet1.factory;

using Projet1.database;
using Projet1.entity;
using Projet1.repository;


class RepositoryFactory
{
    
    public static EtudiantRepository CreateEtudiantRepository()
    {
        
        return EtudiantRepositoryImpl.GetInstance(DatabaseFactory.CreateDatabase());
    }

    public static NoteRepository CreateNoteRepository()
    {
        
        return NoteRepositoryImpl.GetInstance(DatabaseFactory.CreateDatabase());
    }
}