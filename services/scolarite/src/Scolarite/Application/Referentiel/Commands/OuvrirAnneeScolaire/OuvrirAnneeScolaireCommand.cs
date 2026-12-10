using BuildingBlocks.Application.Messaging;
using BuildingBlocks.Application.Securite;
using BuildingBlocks.Domain.Results;
using Scolarite.Application.Echanges;
using Scolarite.Domain.Referentiel;

namespace Scolarite.Application.Referentiel.Commands.OuvrirAnneeScolaire;

/// <summary>Crée l'année, la découpe en trimestres ou semestres et l'ouvre (une seule année ouverte par école).</summary>
[Autoriser(Roles.Directeur)]
public sealed record OuvrirAnneeScolaireCommand(DateOnly Debut, DateOnly Fin, TypePeriodeDto TypePeriode, IReadOnlyList<PlagePeriode> Periodes)
    : ICommand<Result<Guid>>;
