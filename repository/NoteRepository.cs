namespace Projet1.repository;
using Projet1.entity;
public interface NoteRepository : IRepository
{
    void AjouterNote(double n,Etudiant objet);
}