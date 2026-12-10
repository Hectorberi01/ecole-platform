using System.Linq.Expressions;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion;

namespace BuildingBlocks.Persistence.Conventions;

/// <summary>Identifiant typé XxxId(Guid Value) vers uuid.</summary>
public sealed class ConvertisseurIdentifiant<TId>() : ValueConverter<TId, Guid>(VersGuid, DepuisGuid)
    where TId : struct
{
    private static readonly Expression<Func<TId, Guid>> VersGuid = Construire();
    private static readonly Expression<Func<Guid, TId>> DepuisGuid = ConstruireInverse();

    private static Expression<Func<TId, Guid>> Construire()
    {
        var id = Expression.Parameter(typeof(TId), "id");
        return Expression.Lambda<Func<TId, Guid>>(Expression.Property(id, "Value"), id);
    }

    private static Expression<Func<Guid, TId>> ConstruireInverse()
    {
        var valeur = Expression.Parameter(typeof(Guid), "valeur");
        return Expression.Lambda<Func<Guid, TId>>(Expression.New(typeof(TId).GetConstructor([typeof(Guid)])!, valeur), valeur);
    }
}
