using BuildingBlocks.Application.Abstractions;
using BuildingBlocks.Application.Messaging;
using BuildingBlocks.Domain.Results;
using Identite.Application.Abstractions;
using Identite.Application.IntegrationEvents;
using Identite.Contracts.V1;
using Identite.Domain.Comptes;
using DemandeOtp = Identite.Domain.Sessions.DemandeOtp;
using CodeOtpHache = Identite.Domain.Sessions.CodeOtpHache;

namespace Identite.Application.Sessions.Commands.DemanderOtp;

internal sealed class DemanderOtpHandler(
    IUtilisateurRepository utilisateurs,
    IDemandeOtpRepository demandes,
    IHacheurSecret hacheur,
    IIntegrationEventPublisher publicateur,
    TimeProvider temps) : ICommandHandler<DemanderOtpCommand, Result<OtpEnvoye>>
{
    public async Task<Result<OtpEnvoye>> Handle(DemanderOtpCommand request, CancellationToken cancellationToken)
    {
        var telephone = Telephone.Depuis(request.Telephone);
        if (telephone.IsFailure)
        {
            return telephone.Error;
        }

        // Numéro inconnu, compte bloqué ou désactivé : même réponse, aucun SMS.
        var utilisateur = await utilisateurs.ParTelephoneAsync(telephone.Value, cancellationToken);
        if (utilisateur is null || utilisateur.EstBloque || utilisateur.EstDesactive)
        {
            return new OtpEnvoye(Guid.CreateVersion7(), temps.GetUtcNow() + DemandeOtp.Validite);
        }

        var recentes = await demandes.CompterDepuisAsync(telephone.Value, temps.GetUtcNow() - DemandeOtp.FenetreAntiAbus, cancellationToken);
        var code = hacheur.GenererCodeOtp();
        var demande = DemandeOtp.Demander(telephone.Value, CodeOtpHache.Depuis(hacheur.Empreinte(code)).Value, recentes, temps);
        if (demande.IsFailure)
        {
            return demande.Error;
        }

        demandes.Add(demande.Value);

        // Le code en clair part directement à Communication (le domaine ne connaît que l'empreinte).
        var otp = new OtpDemande(demande.Value.Id.Value, telephone.Value.Numero, code, demande.Value.ExpireLe);
        publicateur.Publish(IdentiteEvenements.OtpDemande, otp.DemandeOtpId.ToString(), otp, TenantEvenement.Plateforme);
        return new OtpEnvoye(demande.Value.Id.Value, demande.Value.ExpireLe);
    }
}
