using BuildingBlocks.Application.Messaging;
using BuildingBlocks.Application.Securite;
using BuildingBlocks.Domain.Results;
using Finance.Application.Echanges;

namespace Finance.Application.Facturation.Commands.ChoisirFraisFacultatifs;

/// <summary>Frais facultatifs suivis par l'élève (cantine, transport...) : tous ceux choisis, les autres sont retirés de l'échéancier.</summary>
[Autoriser(Roles.Directeur, Roles.Secretaire, Roles.Comptable, Roles.Caissier)]
public sealed record ChoisirFraisFacultatifsCommand(Guid EcheancierId, Guid ClasseId, IReadOnlyList<TypeFraisDto> Types) : ICommand<Result>;
