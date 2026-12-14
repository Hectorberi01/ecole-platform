using BuildingBlocks.Domain;
using BuildingBlocks.Domain.Results;
using Identite.Domain.Comptes;

namespace Identite.Domain.Sessions;

/// <summary>Mot de passe oublié : code à usage unique envoyé par e-mail, valable 15 minutes, 3 essais.</summary>
public sealed class DemandeReinitialisation : AggregateRoot<DemandeReinitialisationId>
{
    public const int EssaisMaximum = 3;
    public const int DemandesMaximumParFenetre = 3;
    public static readonly TimeSpan Validite = TimeSpan.FromMinutes(15);
    public static readonly TimeSpan FenetreAntiAbus = TimeSpan.FromMinutes(15);

#pragma warning disable CS8618 // Propriétés renseignées par EF à la matérialisation.
    /// <summary>Réservé à EF Core (matérialisation).</summary>
    private DemandeReinitialisation()
        : base(default)
    {
    }
#pragma warning restore CS8618

    private DemandeReinitialisation(DemandeReinitialisationId id, UtilisateurId utilisateur, CodeOtpHache code, DateTimeOffset demandeeLe)
        : base(id)
    {
        Utilisateur = utilisateur;
        Code = code;
        DemandeeLe = demandeeLe;
        ExpireLe = demandeeLe + Validite;
        Statut = StatutDemandeOtp.EnAttente;
    }

    public UtilisateurId Utilisateur { get; private set; }

    public CodeOtpHache Code { get; private set; }

    public DateTimeOffset DemandeeLe { get; private set; }

    public DateTimeOffset ExpireLe { get; private set; }

    public int Essais { get; private set; }

    public StatutDemandeOtp Statut { get; private set; }

    /// <summary>demandesRecentes : demandes du même compte dans la fenêtre anti-abus.</summary>
    public static Result<DemandeReinitialisation> Demander(UtilisateurId utilisateur, CodeOtpHache code, int demandesRecentes, TimeProvider temps)
    {
        ArgumentNullException.ThrowIfNull(code);
        ArgumentNullException.ThrowIfNull(temps);
        ArgumentOutOfRangeException.ThrowIfNegative(demandesRecentes);
        if (demandesRecentes >= DemandesMaximumParFenetre)
        {
            return SessionsErrors.TropDeDemandesReinitialisation;
        }

        return new DemandeReinitialisation(DemandeReinitialisationId.Nouveau(), utilisateur, code, temps.GetUtcNow());
    }

    /// <summary>Un code faux consomme un essai ; au troisième, la demande est bloquée.</summary>
    public Result Utiliser(CodeOtpHache saisi, TimeProvider temps)
    {
        ArgumentNullException.ThrowIfNull(saisi);
        ArgumentNullException.ThrowIfNull(temps);
        switch (Statut)
        {
            case StatutDemandeOtp.Validee:
                return Result.Failure(SessionsErrors.OtpDejaUtilise);
            case StatutDemandeOtp.Bloquee:
                return Result.Failure(SessionsErrors.OtpBloque);
        }

        if (temps.GetUtcNow() > ExpireLe)
        {
            return Result.Failure(SessionsErrors.OtpExpire);
        }

        if (!Code.Correspond(saisi))
        {
            Essais++;
            if (Essais < EssaisMaximum)
            {
                return Result.Failure(SessionsErrors.OtpIncorrect);
            }

            Statut = StatutDemandeOtp.Bloquee;
            return Result.Failure(SessionsErrors.OtpBloque);
        }

        Statut = StatutDemandeOtp.Validee;
        return Result.Success();
    }
}
