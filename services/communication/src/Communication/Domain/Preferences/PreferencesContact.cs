using BuildingBlocks.Domain;
using BuildingBlocks.Domain.Results;
using Communication.Domain.Modeles;
using Communication.Domain.Notifications;

namespace Communication.Domain.Preferences;

/// <summary>Langue et canaux refusés par un utilisateur dans une école. Le code de connexion (OTP) passe toujours.</summary>
public sealed class PreferencesContact : AggregateRoot<PreferencesContactId>, ITenantOwned
{
    private readonly List<Desinscription> _desinscriptions = [];

    private PreferencesContact(PreferencesContactId id, Guid tenantId, Guid utilisateur, Langue langue)
        : base(id)
    {
        TenantId = tenantId;
        Utilisateur = utilisateur;
        Langue = langue;
    }

    public Guid TenantId { get; private set; }

    public Guid Utilisateur { get; private set; }

    public Langue Langue { get; private set; }

    public IReadOnlyCollection<Desinscription> Desinscriptions => _desinscriptions.AsReadOnly();

    public static PreferencesContact Creer(EcoleId ecole, Guid utilisateur, Langue langue) =>
        new(PreferencesContactId.Nouveau(), ecole.Value, utilisateur, langue);

    public bool Accepte(Canal canal, EvenementDeclencheur evenement) =>
        EvenementsSecurite.Concerne(evenement) || !_desinscriptions.Any(d => d.Couvre(canal, evenement));

    public void ChangerLangue(Langue langue, TimeProvider temps)
    {
        ArgumentNullException.ThrowIfNull(temps);
        if (langue != Langue)
        {
            Langue = langue;
            Raise(new PreferencesModifiees(Id, Utilisateur, temps.GetUtcNow()));
        }
    }

    public Result SeDesinscrire(Canal canal, EvenementDeclencheur? evenement, TimeProvider temps)
    {
        ArgumentNullException.ThrowIfNull(temps);
        if (evenement is { } e && EvenementsSecurite.Concerne(e))
        {
            return Result.Failure(PreferencesErrors.EvenementObligatoire);
        }

        if (_desinscriptions.Any(d => d.Canal == canal && (d.Evenement is null || d.Evenement == evenement)))
        {
            return Result.Failure(PreferencesErrors.DejaDesinscrit);
        }

        var maintenant = temps.GetUtcNow();
        _desinscriptions.Add(Desinscription.Creer(canal, evenement, maintenant));
        Raise(new PreferencesModifiees(Id, Utilisateur, maintenant));
        return Result.Success();
    }

    public Result SeReinscrire(Canal canal, EvenementDeclencheur? evenement, TimeProvider temps)
    {
        ArgumentNullException.ThrowIfNull(temps);
        var retirees = _desinscriptions.RemoveAll(d => d.Canal == canal && d.Evenement == evenement);
        if (retirees == 0)
        {
            return Result.Failure(PreferencesErrors.PasDesinscrit);
        }

        Raise(new PreferencesModifiees(Id, Utilisateur, temps.GetUtcNow()));
        return Result.Success();
    }
}
