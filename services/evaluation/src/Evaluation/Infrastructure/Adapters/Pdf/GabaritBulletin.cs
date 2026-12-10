using System.Text.Json;
using BuildingBlocks.Adapters.Pdf;
using Evaluation.Application.Bulletins.Commands.PublierBulletins;
using QuestPDF.Infrastructure;

namespace Evaluation.Infrastructure.Adapters.Pdf;

/// <summary>Bulletin de notes d'une période : une ligne par matière, moyenne générale et rang.</summary>
internal sealed class GabaritBulletin : IGabaritPdf
{
    public string Nom => PublierBulletinsCommand.Gabarit;

    public void Composer(IDocumentContainer document, JsonElement modele) =>
        document.PageA4("Bulletin de notes", page =>
        {
            page.Spacing(4);
            page.Champ("Élève", modele.Texte("Eleve"));
            page.Champ("Classe", modele.Texte("Classe"));
            page.Champ("Période", modele.Texte("Periode"));
            page.Tableau(
                ["Matière", "Coef.", "Moyenne", "Rang", "Appréciation"],
                modele.Liste("Lignes").Select(l => (IReadOnlyList<string>)[l.Texte("Matiere"), l.Texte("Coefficient"), l.Texte("Moyenne"), l.Texte("Rang"), l.Texte("Appreciation")]));
            page.Champ("Moyenne générale", modele.Texte("MoyenneGenerale"));
            page.Champ("Rang", modele.Texte("Rang"));
        });
}
