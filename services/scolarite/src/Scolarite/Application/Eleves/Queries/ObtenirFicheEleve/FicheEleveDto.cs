namespace Scolarite.Application.Eleves.Queries.ObtenirFicheEleve;

public sealed record FicheEleveDto(
    Guid Id,
    string Matricule,
    string IdentifiantPlateforme,
    string Nom,
    string Prenoms,
    string Sexe,
    DateOnly DateNaissance,
    string? LieuNaissance,
    string? Classe,
    IReadOnlyList<TuteurDto> Tuteurs,
    string? Photo = null);
