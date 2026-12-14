using BuildingBlocks.Application.Messaging;
using BuildingBlocks.Domain;
using BuildingBlocks.Domain.Results;
using Identite.Application.Abstractions;
using Identite.Domain.Comptes;

namespace Identite.Application.Comptes.Commands.RetirerEnfantDuCompte;

internal sealed class RetirerEnfantDuCompteHandler(IUtilisateurRepository utilisateurs) : ICommandHandler<RetirerEnfantDuCompteCommand, Result>
{
    /// <summary>Rejouable : un élève déjà retiré (ou un compte inconnu) ne fait pas échouer l'événement.</summary>
    public async Task<Result> Handle(RetirerEnfantDuCompteCommand request, CancellationToken cancellationToken)
    {
        var utilisateur = await utilisateurs.GetAsync(new UtilisateurId(request.UtilisateurId), cancellationToken);
        if (utilisateur is null)
        {
            return Result.Success();
        }

        var retrait = utilisateur.DetacherEnfant(new EcoleId(request.EcoleId), request.EleveId);
        return retrait.IsFailure && retrait.Error == ComptesErrors.EnfantNonSuivi ? Result.Success() : retrait;
    }
}
