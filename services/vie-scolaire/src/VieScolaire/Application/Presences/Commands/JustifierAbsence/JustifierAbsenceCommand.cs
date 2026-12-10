using BuildingBlocks.Application.Messaging;
using BuildingBlocks.Application.Securite;
using BuildingBlocks.Domain.Results;

namespace VieScolaire.Application.Presences.Commands.JustifierAbsence;

/// <summary>Le parent dépose un justificatif (Piece : clé du fichier stocké) ; la vie scolaire l'accepte ou le refuse.</summary>
[Autoriser(Roles.Parent)]
public sealed record JustifierAbsenceCommand(Guid AbsenceId, string Motif, Stream? Piece = null, string? NomPiece = null) : ICommand<Result>;
