using BuildingBlocks.Application.Abstractions;
using BuildingBlocks.Application.Messaging;
using BuildingBlocks.Domain.Results;
using Identite.Application.Abstractions;
using Identite.Application.IntegrationEvents;
using Identite.Contracts.V1;
using Identite.Domain.Comptes;
using Identite.Domain.Sessions;

namespace Identite.Application.Sessions.Commands.DemanderReinitialisation;

internal sealed class DemanderReinitialisationHandler(
    IUtilisateurRepository utilisateurs,
    IDemandeReinitialisationRepository demandes,
    IHacheurSecret hacheur,
    IIntegrationEventPublisher publicateur,
    TimeProvider temps) : ICommandHandler<DemanderReinitialisationCommand, Result<ReinitialisationDemandee>>
{
    public async Task<Result<ReinitialisationDemandee>> Handle(DemanderReinitialisationCommand request, CancellationToken cancellationToken)
    {
        var leurre = new ReinitialisationDemandee(Guid.CreateVersion7(), temps.GetUtcNow() + DemandeReinitialisation.Validite);
        var email = Email.Depuis(request.Email);
        if (email.IsFailure)
        {
            return email.Error;
        }

        // Adresse inconnue, compte sans mot de passe, bloqué ou désactivé : même réponse, aucun e-mail.
        var utilisateur = await utilisateurs.ParEmailAsync(email.Value, cancellationToken);
        if (utilisateur is null || utilisateur.MotDePasse is null || utilisateur.EstBloque || utilisateur.EstDesactive)
        {
            return leurre;
        }

        var recentes = await demandes.CompterDepuisAsync(utilisateur.Id, temps.GetUtcNow() - DemandeReinitialisation.FenetreAntiAbus, cancellationToken);
        var code = hacheur.GenererCodeOtp();
        var demande = DemandeReinitialisation.Demander(utilisateur.Id, CodeOtpHache.Depuis(hacheur.Empreinte(code)).Value, recentes, temps);
        if (demande.IsFailure)
        {
            return demande.Error;
        }

        demandes.Add(demande.Value);

        // Le code en clair part directement à Communication (le domaine ne garde que l'empreinte).
        var evenement = new ReinitialisationMotDePasseDemandee(demande.Value.Id.Value, email.Value.Valeur, code, demande.Value.ExpireLe);
        publicateur.Publish(IdentiteEvenements.ReinitialisationMotDePasseDemandee, evenement.DemandeId.ToString(), evenement, TenantEvenement.Plateforme);
        return new ReinitialisationDemandee(demande.Value.Id.Value, demande.Value.ExpireLe);
    }
}
