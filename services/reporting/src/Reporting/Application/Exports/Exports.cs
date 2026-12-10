namespace Reporting.Application.Exports;

/// <summary>Un export est rangé sous son école et son demandeur (exports/{ecole}/{demandeur}/{id}.{ext}) : seul le demandeur le télécharge.</summary>
internal static class Exports
{
    public static string Dossier(Guid ecole, Guid? demandeur, Guid export) => $"exports/{ecole}/{demandeur?.ToString() ?? "systeme"}/{export}";
}
