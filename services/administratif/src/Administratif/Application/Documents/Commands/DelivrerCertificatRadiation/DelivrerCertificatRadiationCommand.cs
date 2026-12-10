using BuildingBlocks.Application.Messaging;
using BuildingBlocks.Application.Securite;
using BuildingBlocks.Domain.Results;

namespace Administratif.Application.Documents.Commands.DelivrerCertificatRadiation;

/// <summary>Interne (élève transféré) : certificat de radiation de l'école d'origine.</summary>
[Autoriser(Systeme = true)]
[SansEcole]
public sealed record DelivrerCertificatRadiationCommand(Guid EcoleId, Guid EleveId) : ICommand<Result>;
