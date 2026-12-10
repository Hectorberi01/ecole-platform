using BuildingBlocks.Domain;
using BuildingBlocks.Domain.Results;
using Identite.Domain.Comptes;

namespace Identite.Domain.Sessions;

/// <summary>Code à usage unique envoyé par SMS : valable 5 minutes, 3 essais.</summary>
public sealed class DemandeOtp : AggregateRoot<DemandeOtpId>
{
    public const int EssaisMaximum = 3;
    public const int DemandesMaximumParFenetre = 3;
    public static readonly TimeSpan Validite = TimeSpan.FromMinutes(5);
    public static readonly TimeSpan FenetreAntiAbus = TimeSpan.FromMinutes(15);

    private DemandeOtp(DemandeOtpId id, Telephone telephone, CodeOtpHache code, DateTimeOffset demandeeLe)
        : base(id)
    {
        Telephone = telephone;
        Code = code;
        DemandeeLe = demandeeLe;
        ExpireLe = demandeeLe + Validite;
        Statut = StatutDemandeOtp.EnAttente;
    }

    public Telephone Telephone { get; private set; }

    public CodeOtpHache Code { get; private set; }

    public DateTimeOffset DemandeeLe { get; private set; }

    public DateTimeOffset ExpireLe { get; private set; }

    public int Essais { get; private set; }

    public StatutDemandeOtp Statut { get; private set; }

    /// <summary>demandesRecentes : demandes du même numéro dans la fenêtre anti-abus (15 minutes).</summary>
    public static Result<DemandeOtp> Demander(Telephone telephone, CodeOtpHache code, int demandesRecentes, TimeProvider temps)
    {
        ArgumentNullException.ThrowIfNull(telephone);
        ArgumentNullException.ThrowIfNull(code);
        ArgumentNullException.ThrowIfNull(temps);
        ArgumentOutOfRangeException.ThrowIfNegative(demandesRecentes);
        if (demandesRecentes >= DemandesMaximumParFenetre)
        {
            return SessionsErrors.TropDeDemandes;
        }

        var demande = new DemandeOtp(DemandeOtpId.Nouveau(), telephone, code, temps.GetUtcNow());
        demande.Raise(new OtpDemande(demande.Id, demande.DemandeeLe));
        return demande;
    }

    /// <summary>Un code faux consomme un essai ; au troisième, la demande est bloquée.</summary>
    public Result Verifier(CodeOtpHache saisi, TimeProvider temps)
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
