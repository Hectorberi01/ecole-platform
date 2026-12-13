using BuildingBlocks.Application.Messaging;
using BuildingBlocks.Application.Securite;
using BuildingBlocks.Domain.Results;

namespace Scolarite.Application.Eleves.Queries.ObtenirFicheEleve;

/// <summary>Personnel de l'école ; parent seulement pour ses enfants.</summary>
[Autoriser(Roles.Fondateur, Roles.Directeur, Roles.Censeur, Roles.Secretaire, Roles.Intendant, Roles.Caissier, Roles.Comptable, Roles.Enseignant, Roles.Surveillant, Roles.Parent, Roles.ParentHistorique, Roles.Eleve)]
public sealed record ObtenirFicheEleveQuery(Guid EleveId) : IQuery<Result<FicheEleveDto>>, IConcerneEleve;
