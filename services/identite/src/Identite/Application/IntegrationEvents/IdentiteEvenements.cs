using BuildingBlocks.Application.Abstractions;
using Identite.Contracts.V1;

namespace Identite.Application.IntegrationEvents;

/// <summary>Événements publiés par Identite.</summary>
public static class IdentiteEvenements
{
    private const int V = IdentiteTypesEvenements.Version;

    public static readonly IntegrationEventDescriptor EcoleCreee = new(IdentiteTopics.Ecole, IdentiteTypesEvenements.EcoleCreee, V);
    public static readonly IntegrationEventDescriptor ParametresEcoleModifies = new(IdentiteTopics.Ecole, IdentiteTypesEvenements.ParametresEcoleModifies, V);
    public static readonly IntegrationEventDescriptor EcoleSuspendue = new(IdentiteTopics.Ecole, IdentiteTypesEvenements.EcoleSuspendue, V);
    public static readonly IntegrationEventDescriptor EcoleReactivee = new(IdentiteTopics.Ecole, IdentiteTypesEvenements.EcoleReactivee, V);
    public static readonly IntegrationEventDescriptor UtilisateurCree = new(IdentiteTopics.Utilisateur, IdentiteTypesEvenements.UtilisateurCree, V);
    public static readonly IntegrationEventDescriptor UtilisateurBloque = new(IdentiteTopics.Utilisateur, IdentiteTypesEvenements.UtilisateurBloque, V);
    public static readonly IntegrationEventDescriptor UtilisateurDebloque = new(IdentiteTopics.Utilisateur, IdentiteTypesEvenements.UtilisateurDebloque, V);
    public static readonly IntegrationEventDescriptor RoleAttribue = new(IdentiteTopics.Utilisateur, IdentiteTypesEvenements.RoleAttribue, V);
    public static readonly IntegrationEventDescriptor RoleRetire = new(IdentiteTopics.Utilisateur, IdentiteTypesEvenements.RoleRetire, V);
    public static readonly IntegrationEventDescriptor SessionRevoquee = new(IdentiteTopics.Session, IdentiteTypesEvenements.SessionRevoquee, V);
    public static readonly IntegrationEventDescriptor OtpDemande = new(IdentiteTopics.Otp, IdentiteTypesEvenements.OtpDemande, V);
    public static readonly IntegrationEventDescriptor ReinitialisationMotDePasseDemandee = new(IdentiteTopics.Otp, IdentiteTypesEvenements.ReinitialisationMotDePasseDemandee, V);
    public static readonly IntegrationEventDescriptor CompteTuteurLie = new(IdentiteTopics.Utilisateur, IdentiteTypesEvenements.CompteTuteurLie, V);

    public static IReadOnlyList<IntegrationEventDescriptor> Tous { get; } =
    [
        EcoleCreee, ParametresEcoleModifies, EcoleSuspendue, EcoleReactivee, UtilisateurCree, UtilisateurBloque,
        UtilisateurDebloque, RoleAttribue, RoleRetire, SessionRevoquee, OtpDemande, ReinitialisationMotDePasseDemandee, CompteTuteurLie,
    ];
}
