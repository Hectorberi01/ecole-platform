using BuildingBlocks.Application.Messaging;
using BuildingBlocks.Application.Securite;
using BuildingBlocks.Domain.Results;

namespace Scolarite.Application.Referentiel.Commands.FermerClasse;

/// <summary>Classe vide seulement : elle n'est plus proposée aux inscriptions.</summary>
[Autoriser(Roles.Directeur, Roles.Censeur)]
public sealed record FermerClasseCommand(Guid ClasseId) : ICommand<Result>;
