using System.Linq.Expressions;
using System.Reflection;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion;

namespace BuildingBlocks.Persistence.Conventions;

/// <summary>Value object à une valeur vers cette valeur ; reconstruit par son constructeur privé à un paramètre.</summary>
public sealed class ConvertisseurValeur<TValeur, TPrimitif> : ValueConverter<TValeur, TPrimitif>
    where TValeur : class
{
    public ConvertisseurValeur(PropertyInfo interne)
        : base(Vers(interne), Depuis())
    {
    }

    private static Expression<Func<TValeur, TPrimitif>> Vers(PropertyInfo interne)
    {
        var valeur = Expression.Parameter(typeof(TValeur), "v");
        return Expression.Lambda<Func<TValeur, TPrimitif>>(Expression.Property(valeur, interne), valeur);
    }

    private static Expression<Func<TPrimitif, TValeur>> Depuis()
    {
        var ctor = typeof(TValeur).GetConstructor(BindingFlags.NonPublic | BindingFlags.Public | BindingFlags.Instance, [typeof(TPrimitif)])
            ?? throw new InvalidOperationException($"{typeof(TValeur).Name} n'a pas de constructeur ({typeof(TPrimitif).Name}).");
        var brut = Expression.Parameter(typeof(TPrimitif), "p");
        return Expression.Lambda<Func<TPrimitif, TValeur>>(Expression.New(ctor, brut), brut);
    }
}
