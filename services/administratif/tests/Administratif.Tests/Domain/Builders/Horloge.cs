using Microsoft.Extensions.Time.Testing;

namespace Administratif.Tests.Domain.Builders;

/// <summary>Horloge de test figée à une date donnée (UTC).</summary>
public static class Horloge
{
    public static FakeTimeProvider Au(int annee, int mois, int jour) => new(new DateTimeOffset(annee, mois, jour, 8, 0, 0, TimeSpan.Zero));
}
