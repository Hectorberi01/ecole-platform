using System.Globalization;
using BuildingBlocks.Application.Abstractions;
using BuildingBlocks.Application.Messaging;
using Communication.Application.Abstractions;
using Communication.Application.Echanges;
using Communication.Application.Notifications.Commands.EnvoyerNotification;
using Communication.Application.Preferences.Commands.CrediterQuotaSms;
using Communication.Application.Preferences.Commands.DefinirQuotaInclus;
using Communication.Domain.Modeles;
using Evaluation.Contracts.V1;
using Finance.Contracts.V1;
using Identite.Contracts.V1;
using Plateforme.Contracts.V1;
using Scolarite.Contracts.V1;
using VieScolaire.Contracts.V1;

namespace Communication.Application.IntegrationEvents;

/// <summary>Événements des autres services : une notification par parent ou membre de la direction concerné, ou un crédit de quota.</summary>
internal sealed class EvenementsEntrants(ISender sender, IAnnuaireContacts annuaire) :
    IIntegrationEventHandler<OtpDemande>,
    IIntegrationEventHandler<ReinitialisationMotDePasseDemandee>,
    IIntegrationEventHandler<AbsenceSignalee>,
    IIntegrationEventHandler<RetardSignale>,
    IIntegrationEventHandler<PaiementEchoue>,
    IIntegrationEventHandler<SanctionPrononcee>,
    IIntegrationEventHandler<NotesPubliees>,
    IIntegrationEventHandler<BulletinPublie>,
    IIntegrationEventHandler<EcheanceEnRetard>,
    IIntegrationEventHandler<RelanceImpayeEnvoyee>,
    IIntegrationEventHandler<PaiementRecu>,
    IIntegrationEventHandler<EleveTransfere>,
    IIntegrationEventHandler<CreditsSmsAchetes>,
    IIntegrationEventHandler<AbonnementActive>,
    IIntegrationEventHandler<AbonnementRenouvele>,
    IIntegrationEventHandler<SeuilCreditsSmsAtteint>,
    IIntegrationEventHandler<FactureSaasEmise>,
    IIntegrationEventHandler<FactureSaasEnRetard>,
    IIntegrationEventHandler<BudgetDepasse>,
    IIntegrationEventHandler<AccesAssistanceAccorde>
{
    // Espace simple comme séparateur de milliers : lisible dans un SMS.
    private static readonly NumberFormatInfo Milliers = new() { NumberGroupSeparator = " " };

    public async Task HandleAsync(OtpDemande data, IntegrationEventContext context, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(data);
        var commande = new EnvoyerNotificationCommand(EvenementDeclencheurDto.CodeOtp, new Dictionary<string, string> { ["code"] = data.Code }, Telephone: data.Telephone);
        (await sender.Send(commande, cancellationToken)).LeverSiEchec(nameof(OtpDemande));
    }

    public async Task HandleAsync(ReinitialisationMotDePasseDemandee data, IntegrationEventContext context, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(data);
        var commande = new EnvoyerNotificationCommand(EvenementDeclencheurDto.ReinitialisationMotDePasse, new Dictionary<string, string> { ["code"] = data.Code }, Email: data.Email);
        (await sender.Send(commande, cancellationToken)).LeverSiEchec(nameof(ReinitialisationMotDePasseDemandee));
    }

    public Task HandleAsync(AbsenceSignalee data, IntegrationEventContext context, CancellationToken cancellationToken) =>
        NotifierParentsAsync(data.EleveId, EvenementDeclencheur.AbsenceSignalee, new() { ["date"] = Date(data.Date) }, cancellationToken);

    public Task HandleAsync(RetardSignale data, IntegrationEventContext context, CancellationToken cancellationToken) =>
        NotifierParentsAsync(data.EleveId, EvenementDeclencheur.RetardSignale, new() { ["date"] = data.Date is { } date ? Date(date) : "ce jour" }, cancellationToken);

    /// <summary>Mobile Money refusé ou non confirmé : le parent sait qu'il doit payer à nouveau.</summary>
    public Task HandleAsync(PaiementEchoue data, IntegrationEventContext context, CancellationToken cancellationToken) =>
        NotifierParentsAsync(data.EleveId, EvenementDeclencheur.PaiementEchoue, new() { ["raison"] = data.Raison }, cancellationToken);

    public Task HandleAsync(SanctionPrononcee data, IntegrationEventContext context, CancellationToken cancellationToken) =>
        NotifierParentsAsync(data.EleveId, EvenementDeclencheur.SanctionPrononcee, new() { ["sanction"] = data.Type, ["date"] = Date(data.Debut) }, cancellationToken);

    public async Task HandleAsync(NotesPubliees data, IntegrationEventContext context, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(data);
        foreach (var parent in await annuaire.ParentsDeLaClasseAsync(data.ClasseId, cancellationToken))
        {
            var variables = new Dictionary<string, string> { ["matiere"] = data.Matiere, ["eleve"] = "votre enfant" };
            await EnvoyerAsync(parent.Utilisateur, EvenementDeclencheur.NotesPubliees, variables, cancellationToken);
        }
    }

    public Task HandleAsync(BulletinPublie data, IntegrationEventContext context, CancellationToken cancellationToken) =>
        NotifierParentsAsync(data.EleveId, EvenementDeclencheur.BulletinPublie, [], cancellationToken);

    public Task HandleAsync(EcheanceEnRetard data, IntegrationEventContext context, CancellationToken cancellationToken) =>
        NotifierParentsAsync(data.EleveId, EvenementDeclencheur.EcheanceEnRetard, new() { ["montant"] = Montant(data.Reste, data.Devise), ["date"] = Date(data.DateLimite) }, cancellationToken);

    public Task HandleAsync(RelanceImpayeEnvoyee data, IntegrationEventContext context, CancellationToken cancellationToken) =>
        NotifierParentsAsync(data.EleveId, EvenementDeclencheur.RelanceImpaye, new() { ["montant"] = Montant(data.Reste, data.Devise), ["date"] = Date(data.EnRetardDepuis) }, cancellationToken);

    public Task HandleAsync(PaiementRecu data, IntegrationEventContext context, CancellationToken cancellationToken) =>
        NotifierParentsAsync(data.EleveId, EvenementDeclencheur.PaiementRecu, new() { ["montant"] = Montant(data.Montant, data.Devise), ["recu"] = data.NumeroRecu }, cancellationToken);

    public Task HandleAsync(EleveTransfere data, IntegrationEventContext context, CancellationToken cancellationToken) =>
        NotifierParentsAsync(data.EleveOrigineId, EvenementDeclencheur.EtapeTransfert, new() { ["etape"] = "dossier transmis à la nouvelle école" }, cancellationToken);

    public async Task HandleAsync(CreditsSmsAchetes data, IntegrationEventContext context, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(data);
        (await sender.Send(new CrediterQuotaSmsCommand(data.Credits), cancellationToken)).LeverSiEchec(nameof(CreditsSmsAchetes));
    }

    /// <summary>Quota SMS inclus dans l'offre : défini à l'activation, renouvelé chaque mois par la tâche planifiée.</summary>
    public async Task HandleAsync(AbonnementActive data, IntegrationEventContext context, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(data);
        var jour = DateOnly.FromDateTime(data.ActiveLe.UtcDateTime);
        (await sender.Send(new DefinirQuotaInclusCommand(data.QuotaSmsMensuel, jour), cancellationToken)).LeverSiEchec(nameof(AbonnementActive));
    }

    /// <summary>Renouvellement : quota de l'offre au moment du renouvellement (absent des anciens messages : inchangé).</summary>
    public async Task HandleAsync(AbonnementRenouvele data, IntegrationEventContext context, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(data);
        if (data.QuotaSmsMensuel is not { } quota)
        {
            return;
        }

        var jour = DateOnly.FromDateTime(data.RenouveleLe.UtcDateTime);
        (await sender.Send(new DefinirQuotaInclusCommand(quota, jour), cancellationToken)).LeverSiEchec(nameof(AbonnementRenouvele));
    }

    public Task HandleAsync(SeuilCreditsSmsAtteint data, IntegrationEventContext context, CancellationToken cancellationToken) =>
        NotifierDirectionAsync(EvenementDeclencheur.CreditsSmsBas, new() { ["solde"] = data.Solde.ToString(CultureInfo.InvariantCulture) }, cancellationToken);

    public Task HandleAsync(FactureSaasEmise data, IntegrationEventContext context, CancellationToken cancellationToken) =>
        NotifierDirectionAsync(EvenementDeclencheur.FactureSaasEmise,
            new() { ["numero"] = data.Numero, ["montant"] = Montant(data.Montant, data.Devise), ["date"] = Date(data.Echeance) }, cancellationToken);

    public Task HandleAsync(FactureSaasEnRetard data, IntegrationEventContext context, CancellationToken cancellationToken) =>
        NotifierDirectionAsync(EvenementDeclencheur.FactureSaasEnRetard, new() { ["montant"] = Montant(data.ResteDu, data.Devise) }, cancellationToken);

    public Task HandleAsync(BudgetDepasse data, IntegrationEventContext context, CancellationToken cancellationToken) =>
        NotifierDirectionAsync(EvenementDeclencheur.BudgetDepasse,
            new() { ["categorie"] = data.Categorie, ["consomme"] = Montant(data.Consomme, data.Devise), ["plafond"] = Montant(data.Plafond, data.Devise) }, cancellationToken);

    /// <summary>L'école sait qui accède à ses données : heure du Bénin (UTC+1, sans heure d'été).</summary>
    public Task HandleAsync(AccesAssistanceAccorde data, IntegrationEventContext context, CancellationToken cancellationToken) =>
        NotifierDirectionAsync(EvenementDeclencheur.AccesAssistanceAccorde,
            new() { ["fin"] = data.Fin.ToOffset(TimeSpan.FromHours(1)).ToString("dd/MM/yyyy HH:mm", CultureInfo.InvariantCulture) }, cancellationToken);

    private async Task NotifierDirectionAsync(EvenementDeclencheur evenement, Dictionary<string, string> variables, CancellationToken cancellationToken)
    {
        foreach (var membre in await annuaire.DirectionAsync(cancellationToken))
        {
            await EnvoyerAsync(membre.Utilisateur, evenement, variables, cancellationToken);
        }
    }

    private async Task NotifierParentsAsync(Guid eleve, EvenementDeclencheur evenement, Dictionary<string, string> variables, CancellationToken cancellationToken)
    {
        variables["eleve"] = await annuaire.NomEleveAsync(eleve, cancellationToken) ?? "votre enfant";
        foreach (var parent in await annuaire.ParentsDeLEleveAsync(eleve, cancellationToken))
        {
            await EnvoyerAsync(parent.Utilisateur, evenement, variables, cancellationToken);
        }
    }

    private async Task EnvoyerAsync(Guid utilisateur, EvenementDeclencheur evenement, Dictionary<string, string> variables, CancellationToken cancellationToken) =>
        (await sender.Send(new EnvoyerNotificationCommand(evenement.VersDto(), variables, utilisateur), cancellationToken)).LeverSiEchec(evenement.ToString());

    private static string Date(DateOnly date) => date.ToString("dd/MM/yyyy", CultureInfo.InvariantCulture);

    private static string Montant(long montant, string devise) => $"{montant.ToString("#,0", Milliers)} {devise}";
}
