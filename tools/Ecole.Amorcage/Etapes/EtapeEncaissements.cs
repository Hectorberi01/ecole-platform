using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using Ecole.Amorcage.Jeu;

namespace Ecole.Amorcage.Etapes;

/// <summary>
/// Caisse du jour (caissière) et paiements en espèces : frais d'inscription des inscriptions validées du jeu
/// (Scolarité valide alors l'inscription), puis le montant déjà réglé par chaque famille.
/// </summary>
public sealed class EtapeEncaissements : IEtape
{
    private const string Base = "/api/finance/v1";

    public string Nom => "Finance : caisse et encaissements";

    public async Task ExecuterAsync(ContexteAmorcage c, CancellationToken ct)
    {
        var caissiere = c.Compte(EtapeComptes.Caissier, c.Calavi);
        if (!c.Etat.Fait("caisse:P01"))
        {
            c.Etat.Noter("caisse:P01", await c.Api.PostAsync<Guid>($"{Base}/caisses/sessions", new { poste = "P01", fondInitial = 50_000 }, caissiere, ct));
        }

        var payes = c.Jeu.Finance.GetProperty("payes");
        var aujourdhui = DateOnly.FromDateTime(DateTime.Today);
        var n = 0;
        foreach (var inscription in c.Jeu.Scolarite.GetProperty("inscriptions").EnumerateArray()
                     .Where(i => JeuLauriers.Texte(i, "statut") == "validee" && i.GetProperty("fraisPayes").GetBoolean()))
        {
            var eleveDemo = JeuLauriers.Texte(inscription, "eleveId");
            var cle = $"encaissement:{eleveDemo}";
            if (c.Etat.Fait(cle))
            {
                continue;
            }

            var eleve = c.Etat.Requis($"eleve:{eleveDemo}");

            // L'échéancier est créé par Finance à la réception de la demande d'inscription.
            var solde = await ContexteAmorcage.AttendreQueAsync(
                () => c.Api.GetAsync<JsonElement>($"{Base}/eleves/{eleve}/solde", caissiere, ct),
                s => s.GetProperty("echeances").GetArrayLength() > 0,
                $"échéancier de l'élève {eleveDemo}",
                ct);
            var echeances = solde.GetProperty("echeances").EnumerateArray().ToList();
            var inscriptionDue = echeances.First().GetProperty("montant").GetInt64();
            var dejaDu = echeances.Where(e => DateOnly.Parse(JeuLauriers.Texte(e, "dateLimite"), System.Globalization.CultureInfo.InvariantCulture) <= aujourdhui)
                .Sum(e => e.GetProperty("montant").GetInt64());
            var cible = payes.TryGetProperty(eleveDemo, out var p) && p.GetInt64() >= 0 ? p.GetInt64() : dejaDu;
            var montant = Math.Max(cible, inscriptionDue) - solde.GetProperty("paye").GetInt64();
            if (montant > 0)
            {
                await c.Api.PostAsync<JsonElement>(
                    $"{Base}/encaissements/especes",
                    new { saisieLe = DateTimeOffset.UtcNow, echeancierId = echeances.First().GetProperty("echeancierId").GetGuid(), montant },
                    caissiere,
                    ct,
                    Cle(cle));
            }

            c.Etat.NoterFait(cle);
            if (++n % 50 == 0)
            {
                c.Etat.Enregistrer();
                ContexteAmorcage.Journal($"{n} encaissements");
            }
        }

        ContexteAmorcage.Journal($"{n} encaissements en espèces.");
    }

    /// <summary>Clé d'idempotence stable : une relance ne paie pas deux fois.</summary>
    private static Guid Cle(string texte) => new(SHA256.HashData(Encoding.UTF8.GetBytes(texte)).AsSpan(0, 16));
}
