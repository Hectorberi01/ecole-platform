using BuildingBlocks.Application.Messaging;
using BuildingBlocks.Application.Securite;
using BuildingBlocks.Domain.Results;

namespace Scolarite.Application.Referentiel.Queries.ListerAnneesScolaires;

/// <summary>Années de l'école avec leurs périodes (identifiants utilisés par les notes et les bulletins).</summary>
[Autoriser(Roles.Fondateur, Roles.Directeur, Roles.Censeur, Roles.Secretaire, Roles.Intendant, Roles.Caissier, Roles.Comptable, Roles.Enseignant, Roles.Surveillant, Roles.Parent, Roles.ParentHistorique, Roles.Eleve)]
public sealed record ListerAnneesScolairesQuery : IQuery<Result<IReadOnlyList<AnneeScolaireDto>>>;
