using System.Net;

namespace Ecole.Amorcage.Http;

/// <summary>Réponse en erreur de la gateway, avec le corps ProblemDetails (code métier dans "code" ou "type").</summary>
public sealed class ErreurPasserelle(HttpStatusCode statut, string methode, string chemin, string corps)
    : Exception($"{(int)statut} sur {methode} {chemin} : {corps}")
{
    public HttpStatusCode Statut { get; } = statut;

    public string Corps { get; } = corps;

    public bool Contient(string code) => Corps.Contains(code, StringComparison.Ordinal);
}
