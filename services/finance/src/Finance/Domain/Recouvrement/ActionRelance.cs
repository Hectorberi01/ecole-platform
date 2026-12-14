using BuildingBlocks.Domain;

namespace Finance.Domain.Recouvrement;

/// <summary>Trace d'une relance : SMS, appel ou courrier.</summary>
public sealed class ActionRelance : Entity<ActionRelanceId>
{
#pragma warning disable CS8618 // Propriétés renseignées par EF à la matérialisation.
    /// <summary>Réservé à EF Core (matérialisation).</summary>
    private ActionRelance()
        : base(default!)
    {
    }
#pragma warning restore CS8618

    private ActionRelance(ActionRelanceId id, TypeActionRelance type, PalierRelance palier, DateTimeOffset le, Guid? auteur, ResultatAppel? resultat, string? note, DateOnly? promesse)
        : base(id)
    {
        Type = type;
        Palier = palier;
        Le = le;
        Auteur = auteur;
        Resultat = resultat;
        Note = note;
        Promesse = promesse;
    }

    public TypeActionRelance Type { get; private set; }

    public PalierRelance Palier { get; private set; }

    public DateTimeOffset Le { get; private set; }

    /// <summary>UtilisateurId ; nul pour un envoi automatique.</summary>
    public Guid? Auteur { get; private set; }

    public ResultatAppel? Resultat { get; private set; }

    public string? Note { get; private set; }

    /// <summary>Date promise par le parent pour payer.</summary>
    public DateOnly? Promesse { get; private set; }

    public bool EstUnSms => Type is TypeActionRelance.SmsAutomatique or TypeActionRelance.SmsManuel;

    internal static ActionRelance Creer(TypeActionRelance type, PalierRelance palier, DateTimeOffset le, Guid? auteur = null, ResultatAppel? resultat = null, string? note = null, DateOnly? promesse = null) =>
        new(ActionRelanceId.Nouveau(), type, palier, le, auteur, resultat, note, promesse);
}
