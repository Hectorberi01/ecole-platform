using BuildingBlocks.Domain;
using BuildingBlocks.Domain.Results;
using Finance.Domain.Facturation;

namespace Finance.Domain.Recouvrement;

/// <summary>Suivi d'un impayé, palier par palier, jusqu'au règlement. Un seul dossier ouvert par échéancier.</summary>
public sealed class DossierRelance : AggregateRoot<DossierRelanceId>, ITenantOwned
{
    private const int LongueurNote = 500;
    private const int HorizonPromesse = 60;
    private static readonly TimeSpan EcartSms = TimeSpan.FromHours(48);

    private readonly List<ActionRelance> _actions = [];

#pragma warning disable CS8618 // Propriétés renseignées par EF à la matérialisation.
    /// <summary>Réservé à EF Core (matérialisation).</summary>
    private DossierRelance()
        : base(default!)
    {
    }
#pragma warning restore CS8618

    private DossierRelance(DossierRelanceId id, Guid tenantId, EcheancierId echeancier, Guid eleve, DateOnly enRetardDepuis, DateOnly ouvertLe)
        : base(id)
    {
        TenantId = tenantId;
        Echeancier = echeancier;
        Eleve = eleve;
        EnRetardDepuis = enRetardDepuis;
        OuvertLe = ouvertLe;
        Palier = PalierRelance.Rappel;
        PalierLe = ouvertLe;
    }

    public Guid TenantId { get; private set; }

    public EcheancierId Echeancier { get; private set; }

    /// <summary>EleveId de Scolarite.</summary>
    public Guid Eleve { get; private set; }

    /// <summary>Date limite de la plus ancienne échéance impayée.</summary>
    public DateOnly EnRetardDepuis { get; private set; }

    public DateOnly OuvertLe { get; private set; }

    public PalierRelance Palier { get; private set; }

    public DateOnly PalierLe { get; private set; }

    /// <summary>Tant que la promesse court, les paliers ne montent pas.</summary>
    public DateOnly? PromesseJusquau { get; private set; }

    public DateTimeOffset? ClosLe { get; private set; }

    public bool EstOuvert => ClosLe is null;

    public IReadOnlyCollection<ActionRelance> Actions => _actions.AsReadOnly();

    /// <summary>Le SMS du premier palier part avec le passage en retard de l'échéance.</summary>
    public static DossierRelance Ouvrir(EcoleId ecole, EcheancierId echeancier, Guid eleve, DateOnly enRetardDepuis, TimeProvider temps)
    {
        ArgumentNullException.ThrowIfNull(temps);
        var maintenant = temps.GetUtcNow();
        var dossier = new DossierRelance(DossierRelanceId.Nouveau(), ecole.Value, echeancier, eleve, enRetardDepuis, Jour(maintenant));
        dossier._actions.Add(ActionRelance.Creer(TypeActionRelance.SmsAutomatique, PalierRelance.Rappel, maintenant));
        return dossier;
    }

    /// <summary>Passage quotidien : clôt si tout est réglé, sinon monte d'au plus un palier. Vrai si le dossier a changé.</summary>
    public bool Suivre(Money resteEnRetard, DateOnly enRetardDepuis, DelaisRelance delais, TimeProvider temps)
    {
        ArgumentNullException.ThrowIfNull(delais);
        ArgumentNullException.ThrowIfNull(temps);
        if (!EstOuvert)
        {
            return false;
        }

        var maintenant = temps.GetUtcNow();
        if (resteEnRetard.Amount <= 0)
        {
            ClosLe = maintenant;
            return true;
        }

        var aujourdHui = Jour(maintenant);
        EnRetardDepuis = enRetardDepuis;
        if (PromesseJusquau is { } promesse)
        {
            if (promesse >= aujourdHui)
            {
                return false;
            }

            // Promesse non tenue : les paliers reprennent.
            PromesseJusquau = null;
        }

        if (Palier == PalierRelance.MiseEnDemeure || PalierLe >= aujourdHui)
        {
            return true;
        }

        var suivant = Palier + 1;
        if (aujourdHui.DayNumber - OuvertLe.DayNumber < delais.Pour(suivant))
        {
            return true;
        }

        Palier = suivant;
        PalierLe = aujourdHui;
        if (suivant == PalierRelance.Relance)
        {
            _actions.Add(ActionRelance.Creer(TypeActionRelance.SmsAutomatique, suivant, maintenant));
            Raise(new RelanceEnvoyee(Id, Eleve, resteEnRetard, EnRetardDepuis, false, maintenant));
        }

        return true;
    }

    /// <summary>Compte rendu d'appel ; un parent joint peut promettre une date de paiement.</summary>
    public Result NoterAppel(ResultatAppel resultat, string? note, DateOnly? promesse, Guid auteur, TimeProvider temps)
    {
        ArgumentNullException.ThrowIfNull(temps);
        if (!EstOuvert)
        {
            return Result.Failure(RecouvrementErrors.DossierClos);
        }

        var texte = string.IsNullOrWhiteSpace(note) ? null : note.Trim();
        if (texte?.Length > LongueurNote)
        {
            return Result.Failure(RecouvrementErrors.NoteTropLongue);
        }

        var maintenant = temps.GetUtcNow();
        var aujourdHui = Jour(maintenant);
        if (promesse is { } date && (resultat != ResultatAppel.Joint || date <= aujourdHui || date.DayNumber - aujourdHui.DayNumber > HorizonPromesse))
        {
            return Result.Failure(RecouvrementErrors.PromesseInvalide);
        }

        _actions.Add(ActionRelance.Creer(TypeActionRelance.Appel, Palier, maintenant, auteur, resultat, texte, promesse));
        if (promesse is not null)
        {
            PromesseJusquau = promesse;
        }

        return Result.Success();
    }

    /// <summary>Mise en demeure imprimée et remise (ou envoyée) à la famille.</summary>
    public Result NoterCourrier(Guid auteur, TimeProvider temps)
    {
        ArgumentNullException.ThrowIfNull(temps);
        if (!EstOuvert)
        {
            return Result.Failure(RecouvrementErrors.DossierClos);
        }

        if (Palier != PalierRelance.MiseEnDemeure)
        {
            return Result.Failure(RecouvrementErrors.CourrierPremature);
        }

        _actions.Add(ActionRelance.Creer(TypeActionRelance.Courrier, Palier, temps.GetUtcNow(), auteur));
        return Result.Success();
    }

    /// <summary>SMS envoyé à la demande, au plus un toutes les 48 heures.</summary>
    public Result EnvoyerSms(Money resteEnRetard, Guid auteur, TimeProvider temps)
    {
        ArgumentNullException.ThrowIfNull(temps);
        if (!EstOuvert || resteEnRetard.Amount <= 0)
        {
            return Result.Failure(RecouvrementErrors.DossierClos);
        }

        var maintenant = temps.GetUtcNow();
        if (_actions.Any(a => a.EstUnSms && maintenant - a.Le < EcartSms))
        {
            return Result.Failure(RecouvrementErrors.SmsTropRapproche);
        }

        _actions.Add(ActionRelance.Creer(TypeActionRelance.SmsManuel, Palier, maintenant, auteur));
        Raise(new RelanceEnvoyee(Id, Eleve, resteEnRetard, EnRetardDepuis, true, maintenant));
        return Result.Success();
    }

    private static DateOnly Jour(DateTimeOffset instant) => DateOnly.FromDateTime(instant.UtcDateTime);
}
