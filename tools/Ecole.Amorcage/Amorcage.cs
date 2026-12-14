using Ecole.Amorcage.Etapes;
using Ecole.Amorcage.Etat;
using Ecole.Amorcage.Http;
using Ecole.Amorcage.Jeu;

namespace Ecole.Amorcage;

/// <summary>Enchaîne les étapes dans l'ordre des dépendances entre services. Chaque étape est rejouable.</summary>
public sealed class Amorcage(OptionsAmorcage options)
{
    private static readonly IEtape[] Etapes =
    [
        new EtapePlateforme(),
        new EtapeComptes(),
        new EtapeReferentiel(),
        new EtapePersonnel(),
        new EtapeTarifs(),
        new EtapeEleves(),
        new EtapeEncaissements(),
        new EtapeEvaluation(),
        new EtapeVieScolaire(),
        new EtapeCommunication(),
        new EtapeComptesEleves(),
        new EtapeDocuments(),
        new EtapeAutresEcoles(),
        new EtapeCompteTest(),
        new EtapeIdentifiants(),
    ];

    public async Task ExecuterAsync(CancellationToken ct)
    {
        using var passerelle = new Passerelle(options.Gateway);
        var etat = EtatAmorcage.Charger(options.FichierEtat);
        var contexte = new ContexteAmorcage(options, passerelle, etat, new JeuLauriers(options.DossierDonnees));
        foreach (var etape in Etapes)
        {
            ContexteAmorcage.Journal($"--- {etape.Nom}");
            try
            {
                await etape.ExecuterAsync(contexte, ct);
            }
            finally
            {
                etat.Enregistrer();
            }
        }
    }
}
