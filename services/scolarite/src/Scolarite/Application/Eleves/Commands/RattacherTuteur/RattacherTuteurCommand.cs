using BuildingBlocks.Application.Messaging;
using BuildingBlocks.Application.Securite;
using BuildingBlocks.Domain.Results;
using Scolarite.Application.Echanges;

namespace Scolarite.Application.Eleves.Commands.RattacherTuteur;

/// <summary>Tuteur retrouvé par son téléphone dans l'école (fratrie) ou créé. Identite crée ensuite le compte parent.</summary>
[Autoriser(Roles.Secretaire)]
public sealed record RattacherTuteurCommand(Guid EleveId, string Nom, string Prenoms, string Telephone, LienFamilialDto Lien) : ICommand<Result<Guid>>;
