using BuildingBlocks.Application.Messaging;
using BuildingBlocks.Application.Securite;
using BuildingBlocks.Domain.Results;

namespace Identite.Application.Comptes.Commands.RattacherParent;

/// <summary>Interne (TuteurRattache) : compte du tuteur retrouvé par son téléphone ou créé, puis rôle Parent dans l'école ; Scolarite est prévenu du lien tuteur-compte.</summary>
[Autoriser(Systeme = true)]
[SansEcole]
public sealed record RattacherParentCommand(Guid EcoleId, Guid EleveId, Guid TuteurId, string Nom, string Telephone) : ICommand<Result>;
