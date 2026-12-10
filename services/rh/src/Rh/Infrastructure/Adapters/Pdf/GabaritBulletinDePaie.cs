using System.Text.Json;
using BuildingBlocks.Adapters.Pdf;
using QuestPDF.Infrastructure;
using Rh.Application.Paie.Queries.MonBulletinDePaie;

namespace Rh.Infrastructure.Adapters.Pdf;

/// <summary>Bulletin de paie mensuel : base, primes, retenues, avances, brut et net.</summary>
internal sealed class GabaritBulletinDePaie : IGabaritPdf
{
    public string Nom => MonBulletinDePaieQuery.Gabarit;

    public void Composer(IDocumentContainer document, JsonElement modele)
    {
        var mois = modele.TryGetProperty("Mois", out var m) && m.TryGetInt32(out var numero) && numero is >= 1 and <= 12
            ? MiseEnPage.Francais.DateTimeFormat.GetMonthName(numero)
            : modele.Texte("Mois");
        document.PageA4($"Bulletin de paie — {mois} {(modele.TryGetProperty("Annee", out var annee) ? annee.GetRawText() : "")}", page =>
        {
            page.Spacing(4);
            page.Champ("Employé", modele.Texte("Employe"));
            page.Champ("Salaire de base", modele.Montant("SalaireBase"));
            page.Tableau(
                ["Élément", "Montant"],
                modele.Liste("Primes").Select(p => (IReadOnlyList<string>)[$"Prime : {p.Texte("Libelle")}", p.Montant("Montant")])
                    .Concat(modele.Liste("Retenues").Select(r => (IReadOnlyList<string>)[$"Retenue : {r.Texte("Libelle")}", $"- {r.Montant("Montant")}"])));
            page.Champ("Avances", modele.Montant("Avances"));
            page.Champ("Brut", modele.Montant("Brut"));
            page.Champ("Net à payer", modele.Montant("Net"));
        });
    }
}
