using BuildingBlocks.Domain;
using BuildingBlocks.Domain.Results;

namespace Communication.Domain.Annonces;

/// <summary>Information de l'école à une cible ; modifiable tant qu'elle n'est pas publiée.</summary>
public sealed class Annonce : AggregateRoot<AnnonceId>, ITenantOwned
{
#pragma warning disable CS8618 // Propriétés renseignées par EF à la matérialisation.
    /// <summary>Réservé à EF Core (matérialisation).</summary>
    private Annonce()
        : base(default!)
    {
    }
#pragma warning restore CS8618

    private Annonce(AnnonceId id, Guid tenantId, Guid auteur, string titre, string corps, CibleAnnonce cible)
        : base(id)
    {
        TenantId = tenantId;
        Auteur = auteur;
        Titre = titre;
        Corps = corps;
        Cible = cible;
    }

    public Guid TenantId { get; private set; }

    public Guid Auteur { get; private set; }

    public string Titre { get; private set; }

    public string Corps { get; private set; }

    public CibleAnnonce Cible { get; private set; }

    public DateTimeOffset? PublieeLe { get; private set; }

    public bool EstPubliee => PublieeLe is not null;

    public static Result<Annonce> Rediger(EcoleId ecole, Guid auteur, string titre, string corps, CibleAnnonce cible)
    {
        ArgumentNullException.ThrowIfNull(cible);
        var verification = Verifier(titre, corps);
        return verification.IsFailure ? verification.Error : new Annonce(AnnonceId.Nouveau(), ecole.Value, auteur, titre.Trim(), corps.Trim(), cible);
    }

    public Result Modifier(string titre, string corps, CibleAnnonce cible)
    {
        ArgumentNullException.ThrowIfNull(cible);
        if (EstPubliee)
        {
            return Result.Failure(AnnoncesErrors.DejaPubliee);
        }

        var verification = Verifier(titre, corps);
        if (verification.IsFailure)
        {
            return verification;
        }

        Titre = titre.Trim();
        Corps = corps.Trim();
        Cible = cible;
        return Result.Success();
    }

    public Result Publier(TimeProvider temps)
    {
        ArgumentNullException.ThrowIfNull(temps);
        if (EstPubliee)
        {
            return Result.Failure(AnnoncesErrors.DejaPubliee);
        }

        PublieeLe = temps.GetUtcNow();
        Raise(new AnnoncePubliee(Id, TenantId, Cible.Type, PublieeLe.Value));
        return Result.Success();
    }

    private static Result Verifier(string titre, string corps)
    {
        if (string.IsNullOrWhiteSpace(titre) || titre.Trim().Length is < 3 or > 120)
        {
            return Result.Failure(AnnoncesErrors.TitreInvalide);
        }

        return string.IsNullOrWhiteSpace(corps) || corps.Trim().Length > 5000 ? Result.Failure(AnnoncesErrors.CorpsInvalide) : Result.Success();
    }
}
