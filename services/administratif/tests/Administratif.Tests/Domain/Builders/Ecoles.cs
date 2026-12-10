using BuildingBlocks.Domain;

namespace Administratif.Tests.Domain.Builders;

public static class Ecoles
{
    public static readonly EcoleId LesEtoiles = new(Guid.Parse("0193a5b0-7c1e-7a00-8000-000000000001"));

    public static readonly EcoleId Autre = new(Guid.Parse("0193a5b0-7c1e-7a00-8000-000000000002"));
}
