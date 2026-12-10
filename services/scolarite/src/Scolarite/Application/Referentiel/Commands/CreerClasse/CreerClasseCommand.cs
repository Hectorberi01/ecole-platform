using BuildingBlocks.Application.Messaging;
using BuildingBlocks.Application.Securite;
using BuildingBlocks.Domain.Results;
using Scolarite.Application.Echanges;

namespace Scolarite.Application.Referentiel.Commands.CreerClasse;

/// <summary>Série obligatoire au second cycle, interdite avant.</summary>
[Autoriser(Roles.Directeur, Roles.Censeur)]
public sealed record CreerClasseCommand(Guid AnneeScolaireId, NiveauDto Niveau, SerieDto? Serie, string Nom, int Capacite) : ICommand<Result<Guid>>;
