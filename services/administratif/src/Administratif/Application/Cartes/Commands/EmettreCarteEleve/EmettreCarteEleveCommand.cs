using BuildingBlocks.Application.Messaging;
using BuildingBlocks.Application.Securite;
using BuildingBlocks.Domain.Results;

namespace Administratif.Application.Cartes.Commands.EmettreCarteEleve;

/// <summary>Carte de l'année avec QR ; réémise (nouvelle version, ancien QR invalide) si elle existe déjà. Photo : clé du fichier.</summary>
[Autoriser(Roles.Secretaire)]
public sealed record EmettreCarteEleveCommand(Guid EleveId, Guid AnneeScolaireId, string Photo) : ICommand<Result<Guid>>;
