namespace Projet1.repository;
using Projet1.entity;
public interface EtudiantRepository : IRepository
{
    void Ajouter(Etudiant etudiant);
}