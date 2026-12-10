using BuildingBlocks.Domain;

namespace Plateforme.Domain.CreditsSms;

/// <summary>Crédits consommés par un envoi : la référence est l'identifiant de la notification (Communication).</summary>
public sealed class DebitSms : Entity<DebitSmsId>
{
    private DebitSms(DebitSmsId id, int credits, Guid reference, DateTimeOffset debiteLe)
        : base(id)
    {
        Credits = credits;
        Reference = reference;
        DebiteLe = debiteLe;
    }

    public int Credits { get; private set; }

    public Guid Reference { get; private set; }

    public DateTimeOffset DebiteLe { get; private set; }

    internal static DebitSms Creer(int credits, Guid reference, DateTimeOffset debiteLe) => new(DebitSmsId.Nouveau(), credits, reference, debiteLe);
}
