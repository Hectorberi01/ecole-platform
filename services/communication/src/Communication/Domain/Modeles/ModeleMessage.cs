using BuildingBlocks.Domain;
using BuildingBlocks.Domain.Results;
using Communication.Domain.Notifications;

namespace Communication.Domain.Modeles;

/// <summary>Message type d'une école pour un événement et une langue (CO-02) ; chaque modification incrémente la version.</summary>
public sealed class ModeleMessage : AggregateRoot<ModeleMessageId>, ITenantOwned
{
#pragma warning disable CS8618 // Propriétés renseignées par EF à la matérialisation.
    /// <summary>Réservé à EF Core (matérialisation).</summary>
    private ModeleMessage()
        : base(default!)
    {
    }
#pragma warning restore CS8618

    private ModeleMessage(ModeleMessageId id, Guid tenantId, EvenementDeclencheur evenement, Langue langue, ContenuModele contenu)
        : base(id)
    {
        TenantId = tenantId;
        Evenement = evenement;
        Langue = langue;
        Contenu = contenu;
        Revision = 1;
    }

    public Guid TenantId { get; private set; }

    public EvenementDeclencheur Evenement { get; private set; }

    public Langue Langue { get; private set; }

    public ContenuModele Contenu { get; private set; }

    /// <summary>Révision du texte (1, 2, ...), distincte de la version technique de l'agrégat.</summary>
    public int Revision { get; private set; }

    public static ModeleMessage Creer(EcoleId ecole, EvenementDeclencheur evenement, Langue langue, ContenuModele contenu)
    {
        ArgumentNullException.ThrowIfNull(contenu);
        return new ModeleMessage(ModeleMessageId.Nouveau(), ecole.Value, evenement, langue, contenu);
    }

    public void Modifier(ContenuModele contenu, TimeProvider temps)
    {
        ArgumentNullException.ThrowIfNull(contenu);
        ArgumentNullException.ThrowIfNull(temps);
        if (contenu == Contenu)
        {
            return;
        }

        Contenu = contenu;
        Revision++;
        Raise(new ModeleMessageModifie(Id, Evenement, Langue, Revision, temps.GetUtcNow()));
    }

    public Result<string> Rendre(VariablesMessage variables) => Contenu.Rendre(variables);
}
