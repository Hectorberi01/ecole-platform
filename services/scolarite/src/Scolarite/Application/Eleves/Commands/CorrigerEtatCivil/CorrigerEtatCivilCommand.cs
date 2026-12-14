using BuildingBlocks.Application.Messaging;
using BuildingBlocks.Application.Securite;
using BuildingBlocks.Domain.Results;
using Scolarite.Application.Echanges;

namespace Scolarite.Application.Eleves.Commands.CorrigerEtatCivil;

/// <summary>Corrige l'état civil d'un élève (faute de saisie, acte de naissance). Nom et prénoms suivent dans les autres services.</summary>
[Autoriser(Roles.Fondateur, Roles.Directeur, Roles.Secretaire)]
public sealed record CorrigerEtatCivilCommand(Guid EleveId, string Nom, string Prenoms, SexeDto Sexe, DateOnly DateNaissance, string? LieuNaissance = null) : ICommand<Result>;
