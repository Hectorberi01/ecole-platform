using BuildingBlocks.Application.Abstractions;
using BuildingBlocks.Application.Messaging;
using BuildingBlocks.Domain.Results;
using Identite.Application.Abstractions;
using Identite.Application.Comptes;
using Identite.Domain.Comptes;
using Identite.Domain.Sessions;

namespace Identite.Application.Sessions.Commands.ChoisirNouveauMotDePasse;

internal sealed class ChoisirNouveauMotDePasseHandler(
    IDemandeReinitialisationRepository demandes,
    IUtilisateurRepository utilisateurs,
    ISessionRepository sessions,
    IHacheurSecret hacheur,
    IUnitOfWork uniteDeTravail,
    TimeProvider temps) : ICommandHandler<ChoisirNouveauMotDePasseCommand, Result>
{
    public async Task<Result> Handle(ChoisirNouveauMotDePasseCommand request, CancellationToken cancellationToken)
    {
        var demande = await demandes.GetAsync(new DemandeReinitialisationId(request.DemandeId), cancellationToken);
        if (demande is null)
        {
            return Result.Failure(SessionsErrors.OtpIncorrect);
        }

        var utilisation = demande.Utiliser(CodeOtpHache.Depuis(hacheur.Empreinte(request.Code)).Value, temps);
        if (utilisation.IsFailure)
        {
            // L'essai consommé est enregistré malgré l'échec (blocage au troisième).
            await uniteDeTravail.SaveChangesAsync(cancellationToken);
            return utilisation;
        }

        var utilisateur = await utilisateurs.GetAsync(demande.Utilisateur, cancellationToken);
        if (utilisateur is null || utilisateur.EstBloque || utilisateur.EstDesactive)
        {
            return Result.Failure(SessionsErrors.OtpIncorrect);
        }

        var hache = MotDePasseHache.Depuis(hacheur.HacherMotDePasse(request.NouveauMotDePasse));
        var change = hache.IsSuccess ? utilisateur.ChangerMotDePasse(hache.Value) : Result.Failure(hache.Error);
        if (change.IsSuccess)
        {
            await FermerSessions.ToutesAsync(sessions, utilisateur.Id, temps, cancellationToken);
        }

        return change;
    }
}
