namespace Projet1.service;

using Projet1.repository;
using Projet1.entity;
using Projet1.dto;
using System.Collections.Generic;

class EtudiantService
{
    private EtudiantRepository erp;

    private static EtudiantService instance = null;

    private EtudiantService(EtudiantRepository erp)
    {
        this.erp = erp;
    }

    public static EtudiantService GetInstance(EtudiantRepository erp)
    {
        if (instance == null)
        {
            instance = new EtudiantService(erp);
        }

        return instance;
    }

    // Ajouter un étudiant
    public void AjouterEtudiant(EtudiantDto dto)
    {
        // Transformation DTO vers Entity
        Etudiant etudiant = new Etudiant(
            dto.Matricule,
            dto.Nom,
            dto.Prenom
        );

        erp.Ajouter(etudiant);
    }

   
    public List<EtudiantDto> AfficherEtudiant()
    {
        List<Etudiant> etudiants = erp.Afficher();

        List<EtudiantDto> resultats = new List<EtudiantDto>();

        foreach (Etudiant e in etudiants)
        {
            EtudiantDto dto = new EtudiantDto(
                e.matricule,
                e.nom,
                e.prenom
            );

            resultats.Add(dto);
        }

        return resultats;
    }
}