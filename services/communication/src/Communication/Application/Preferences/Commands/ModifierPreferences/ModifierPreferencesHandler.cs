using BuildingBlocks.Application.Messaging;
using BuildingBlocks.Application.Securite;
using BuildingBlocks.Domain.Results;
using BuildingBlocks.Domain;
using Communication.Application.Abstractions;
using Communication.Application.Echanges;
using Communication.Domain.Preferences;

namespace Communication.Application.Preferences.Commands.ModifierPreferences;

internal sealed class ModifierPreferencesHandler(IPreferencesRepository preferences, IUtilisateurCourant courant, TimeProvider temps)
    : ICommandHandler<ModifierPreferencesCommand, Result>
{
    public async Task<Result> Handle(ModifierPreferencesCommand request, CancellationToken cancellationToken)
    {
        var utilisateur = courant.RequireId();
        var prefs = await preferences.DeAsync(utilisateur, cancellationToken);
        if (prefs is null)
        {
            prefs = PreferencesContact.Creer(new EcoleId(courant.RequireEcoleId()), utilisateur, request.Langue.VersDomaine());
            preferences.Add(prefs);
        }

        prefs.ChangerLangue(request.Langue.VersDomaine(), temps);
        foreach (var choix in request.Choix)
        {
            var resultat = choix.Accepte
                ? prefs.SeReinscrire(choix.Canal.VersDomaine(), choix.Evenement?.VersDomaine(), temps)
                : prefs.SeDesinscrire(choix.Canal.VersDomaine(), choix.Evenement?.VersDomaine(), temps);
            if (resultat.IsFailure)
            {
                return resultat;
            }
        }

        return Result.Success();
    }
}
