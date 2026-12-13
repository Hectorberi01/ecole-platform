using BuildingBlocks.Application.Messaging;
using BuildingBlocks.Persistence.Socle;
using Identite.Application.Comptes.Commands.AmorcerAdministrateurPlateforme;

namespace Identite.Infrastructure.Amorcage;

/// <summary>
/// Étape du job de migration : crée l'administrateur plateforme de la section Identite:AdministrateurInitial
/// (Nom, Email, MotDePasse en secret). Section absente : rien n'est créé.
/// </summary>
internal sealed class AmorcageAdministrateurPlateforme(IConfiguration configuration, ISender sender) : IEtapeMigration
{
    public const string Section = "Identite:AdministrateurInitial";

    public async Task ExecuterAsync(string connexion, CancellationToken cancellationToken)
    {
        var section = configuration.GetSection(Section);
        if (string.IsNullOrWhiteSpace(section["Email"]))
        {
            return;
        }

        var resultat = await sender.Send(
            new AmorcerAdministrateurPlateformeCommand(section["Nom"] ?? "Administrateur plateforme", section["Email"]!, section["MotDePasse"] ?? string.Empty),
            cancellationToken);
        if (resultat.IsFailure)
        {
            throw new InvalidOperationException($"Administrateur plateforme initial non créé : {resultat.Error.Message}");
        }
    }
}
