using BuildingBlocks.Application.Messaging;
using BuildingBlocks.Application.Securite;
using BuildingBlocks.Domain.Results;

namespace Finance.Application.Encaissement.Commands.AnnulerRecu;

/// <summary>Reçu annulé avec motif : imputations retirées, encaissement sorti de la caisse.</summary>
[Autoriser(Roles.Caissier, Roles.Directeur)]
public sealed record AnnulerRecuCommand(string NumeroRecu, string Motif) : ICommand<Result>;
