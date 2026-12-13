namespace Scolarite.Application.Eleves.Queries.RechercherEleves;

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
    Guid? ClasseId);
