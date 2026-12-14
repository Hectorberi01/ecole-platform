namespace Scolarite.Application.Eleves.Queries.RechercherEleves;

/// <summary>Photo : version de la photo (change à chaque nouvelle photo), nulle sans photo ; l'image est sur /eleves/{id}/photo.</summary>
public sealed record EleveResumeDto(
    Guid Id,
    string Matricule,
    string Nom,
    string Prenoms,
    string? Classe,
    bool ReinscriptionProposee,
    string IdentifiantPlateforme,
    string Sexe,
    DateOnly DateNaissance,
    string? LieuNaissance,
    Guid? ClasseId,
    string? Photo = null);
