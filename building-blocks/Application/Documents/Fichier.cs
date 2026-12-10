namespace BuildingBlocks.Application.Documents;

/// <summary>Fichier renvoyé tel quel par l'Api (téléchargement).</summary>
public sealed record Fichier(string Nom, string TypeContenu, byte[] Contenu)
{
    public const string Pdf = "application/pdf";
    public const string Excel = "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet";
}
