using System.Security.Cryptography;
using BuildingBlocks.Domain;

namespace Finance.Domain.Encaissement;

/// <summary>Reçu numéroté (FI-04) avec un jeton de vérification pour le QR. Il ne se supprime jamais : il s'annule.</summary>
public sealed class Recu : Entity<RecuId>
{
#pragma warning disable CS8618 // Propriétés renseignées par EF à la matérialisation.
    /// <summary>Réservé à EF Core (matérialisation).</summary>
    private Recu()
        : base(default!)
    {
    }
#pragma warning restore CS8618

    private Recu(RecuId id, NumeroRecu numero, string jetonVerification, DateTimeOffset emisLe)
        : base(id)
    {
        Numero = numero;
        JetonVerification = jetonVerification;
        EmisLe = emisLe;
    }

    public NumeroRecu Numero { get; private set; }

    /// <summary>Jeton aléatoire imprimé dans le QR : la page de vérification affiche montant et statut.</summary>
    public string JetonVerification { get; private set; }

    public DateTimeOffset EmisLe { get; private set; }

    public bool EstAnnule => AnnuleLe is not null;

    public DateTimeOffset? AnnuleLe { get; private set; }

    public MotifAnnulation? MotifAnnulation { get; private set; }

    internal static Recu Emettre(NumeroRecu numero, DateTimeOffset emisLe) =>
        new(RecuId.Nouveau(), numero, Convert.ToHexString(RandomNumberGenerator.GetBytes(16)), emisLe);

    internal void Annuler(MotifAnnulation motif, DateTimeOffset annuleLe)
    {
        MotifAnnulation = motif;
        AnnuleLe = annuleLe;
    }
}
