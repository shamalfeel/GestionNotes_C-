namespace Projet1.factory;
using Projet1.service;
using Projet1.entity;
using Projet1.repository;

class ServiceFactory
{
    public static EtudiantService CreateEtudiantService()
    {   
        return EtudiantService.GetInstance(RepositoryFactory.CreateEtudiantRepository());
    }

    public static NoteService CreateNoteService()
    {   
        return NoteService.GetInstance(RepositoryFactory.CreateNoteRepository());
    }
}