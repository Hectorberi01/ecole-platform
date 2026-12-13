using BuildingBlocks.Application.Messaging;
using BuildingBlocks.Application.Securite;
using BuildingBlocks.Domain.Results;

namespace Plateforme.Application.Abonnements.Commands.CreerOffre;

/// <summary>Offre du catalogue HBA (prix par élève en XOF, SMS inclus par mois). Nom déjà pris : renvoie l'offre existante.</summary>
[Autoriser(Roles.AdminPlateforme)]
[SansEcole]
public sealed record CreerOffreCommand(string Nom, long PrixParEleve, int QuotaSmsMensuel) : ICommand<Result<Guid>>;
