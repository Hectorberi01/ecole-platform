using BuildingBlocks.Application.HorsLigne;
using BuildingBlocks.Application.Messaging;
using BuildingBlocks.Application.Securite;
using BuildingBlocks.Domain.Results;

namespace Finance.Application.Encaissement.Commands.EncaisserEspeces;

/// <summary>Espèces sur la caisse ouverte du caissier (montant en XOF), imputées aux échéances les plus anciennes. Saisie possible hors ligne.</summary>
[Autoriser(Roles.Caissier)]
public sealed record EncaisserEspecesCommand(Guid IdentifiantClient, DateTimeOffset SaisieLe, Guid EcheancierId, long Montant)
    : ICommand<Result<RecuEmis>>, ICommandeHorsLigne;
