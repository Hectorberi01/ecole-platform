using BuildingBlocks.Domain;
using BuildingBlocks.Domain.Results;

namespace Scolarite.Domain.Familles;

/// <summary>Personne à joindre si le tuteur ne répond pas.</summary>
public sealed class ContactUrgence : ValueObject
{
    private ContactUrgence(string nom, Telephone telephone)
    {
        Nom = nom;
        Telephone = telephone;
    }

    public string Nom { get; }

    public Telephone Telephone { get; }

    public static Result<ContactUrgence> Depuis(string nom, Telephone telephone)
    {
        ArgumentNullException.ThrowIfNull(telephone);
        return string.IsNullOrWhiteSpace(nom) ? TuteurErrors.ContactUrgenceSansNom : new ContactUrgence(nom.Trim(), telephone);
    }

    protected override IEnumerable<object?> GetEqualityComponents()
    {
        yield return Nom;
        yield return Telephone;
    }
}
