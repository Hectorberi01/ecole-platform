using BuildingBlocks.Application.Messaging;
using BuildingBlocks.Application.Securite;
using BuildingBlocks.Domain.Results;
using Scolarite.Application.Abstractions;
using Scolarite.Application.Eleves;
using Scolarite.Domain.Mobilite;

namespace Scolarite.Application.Mobilite.Commands.ConsentirTransfert;

internal sealed class ConsentirTransfertHandler(
    IDemandeTransfertRepository demandes,
    IEleveRepository eleves,
    AccesParent acces,
    IConfirmationOtp otp,
    IUtilisateurCourant courant,
    TimeProvider temps) : ICommandHandler<ConsentirTransfertCommand, Result>
{
    public async Task<Result> Handle(ConsentirTransfertCommand request, CancellationToken cancellationToken)
    {
        var demande = await demandes.GetAsync(new DemandeTransfertId(request.DemandeTransfertId), cancellationToken);
        if (demande is null || demande.EcoleOrigine.Value != courant.RequireEcoleId())
        {
            return Result.Failure(ScolariteErrors.TransfertIntrouvable);
        }

        var eleve = await eleves.GetAsync(demande.EleveOrigine, cancellationToken);
        if (eleve is null || !await acces.EstTuteurDeAsync(eleve, cancellationToken))
        {
            return Result.Failure(ScolariteErrors.PasTuteur);
        }

        if (!await otp.ConfirmerAsync(courant.RequireId(), request.Code, cancellationToken))
        {
            return Result.Failure(ScolariteErrors.CodeConsentementInvalide);
        }

        return demande.Consentir(temps);
    }
}
