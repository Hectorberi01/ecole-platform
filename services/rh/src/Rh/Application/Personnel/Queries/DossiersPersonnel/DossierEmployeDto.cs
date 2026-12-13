namespace Rh.Application.Personnel.Queries.DossiersPersonnel;

/// <summary>UtilisateurId : compte de connexion de l'employé (identifie l'enseignant dans Évaluation et Vie scolaire).</summary>
public sealed record DossierEmployeDto(Guid Id, string Nom, string Prenoms, IReadOnlyList<string> Postes, DateOnly DateEmbauche, DateOnly? DateSortie, bool Actif, IReadOnlyList<ContratDto> Contrats, Guid? UtilisateurId);
