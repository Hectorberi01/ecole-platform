using System.Security.Cryptography;
using System.Text;
using Ecole.Amorcage.Etat;
using Ecole.Amorcage.Http;
using Ecole.Amorcage.Jeu;

namespace Ecole.Amorcage;

/// <summary>Ce que les étapes partagent : gateway, jeu de démo, identifiants créés et comptes connectés.</summary>
public sealed class ContexteAmorcage(OptionsAmorcage options, Passerelle passerelle, EtatAmorcage etat, JeuLauriers jeu)
{
    private readonly Dictionary<string, Session> _comptes = new(StringComparer.Ordinal);

    public OptionsAmorcage Options { get; } = options;

    public Passerelle Api { get; } = passerelle;

    public EtatAmorcage Etat { get; } = etat;

    public JeuLauriers Jeu { get; } = jeu;

    public Session Admin { get; } = new(options.AdminEmail, options.AdminMotDePasse);

    /// <summary>Comptes du personnel créés ou retrouvés : e-mail, nom, rôle, école (pour le fichier des identifiants).</summary>
    public List<(string Email, string Nom, string Role, string Ecole)> Comptes { get; } = [];

    /// <summary>Identifiant réel d'une école du jeu (ex. e-calavi).</summary>
    public Guid Ecole(string idDemo) => Etat.Requis($"ecole:{idDemo}");

    public Guid Calavi => Ecole(JeuLauriers.Calavi);

    /// <summary>Compte du personnel, connecté dans une école.</summary>
    public Session Compte(string email, Guid ecole)
    {
        var cle = $"{email}|{ecole}";
        if (!_comptes.TryGetValue(cle, out var session))
        {
            session = new Session(email, Options.MotDePasseComptes, ecole);
            _comptes[cle] = session;
        }

        return session;
    }

    /// <summary>Clé d'idempotence stable : une relance ne rejoue pas deux fois la même écriture.</summary>
    public static Guid Cle(string texte) => new(SHA256.HashData(Encoding.UTF8.GetBytes(texte)).AsSpan(0, 16));

    public static void Journal(string message) => Console.WriteLine($"[{DateTime.Now:HH:mm:ss}] {message}");

    /// <summary>Attend qu'un événement ait été traité par un autre service (projection, compte créé...).</summary>
    public static async Task<T> AttendreAsync<T>(Func<Task<T>> action, Func<ErreurPasserelle, bool> passagere, CancellationToken ct, int secondes = 120)
    {
        var limite = DateTime.UtcNow.AddSeconds(secondes);
        while (true)
        {
            try
            {
                return await action();
            }
            catch (ErreurPasserelle e) when (passagere(e) && DateTime.UtcNow < limite)
            {
                await Task.Delay(TimeSpan.FromSeconds(2), ct);
            }
        }
    }

    public static async Task<T> AttendreQueAsync<T>(Func<Task<T>> lecture, Func<T, bool> condition, string quoi, CancellationToken ct, int secondes = 120)
    {
        var limite = DateTime.UtcNow.AddSeconds(secondes);
        while (true)
        {
            var valeur = await lecture();
            if (condition(valeur))
            {
                return valeur;
            }

            if (DateTime.UtcNow > limite)
            {
                throw new TimeoutException($"Délai dépassé en attendant : {quoi}.");
            }

            await Task.Delay(TimeSpan.FromSeconds(2), ct);
        }
    }
}
