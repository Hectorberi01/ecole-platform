using System.Text.Json;
using BuildingBlocks.Domain.Results;

namespace BuildingBlocks.Application.Behaviors;

/// <summary>Sérialise la valeur d'un Result réussi et le reconstruit à la relecture.</summary>
internal static class ReponsesHorsLigne
{
    public static string Ecrire<TResponse>(TResponse reponse)
    {
        var type = typeof(TResponse);
        if (type.IsGenericType && type.GetGenericTypeDefinition() == typeof(Result<>))
        {
            var valeur = type.GetProperty(nameof(Result<object>.Value))!.GetValue(reponse);
            return JsonSerializer.Serialize(valeur, type.GetGenericArguments()[0]);
        }

        return "{}";
    }

    public static TResponse Relire<TResponse>(string json)
    {
        var type = typeof(TResponse);
        if (type == typeof(Result))
        {
            return (TResponse)(object)Result.Success();
        }

        if (type.IsGenericType && type.GetGenericTypeDefinition() == typeof(Result<>))
        {
            var valeur = JsonSerializer.Deserialize(json, type.GetGenericArguments()[0]);
            var succes = typeof(Result).GetMethods().Single(m => m.Name == nameof(Result.Success) && m.IsGenericMethodDefinition).MakeGenericMethod(type.GetGenericArguments()[0]);
            return (TResponse)succes.Invoke(null, [valeur])!;
        }

        throw new InvalidOperationException($"Une commande hors ligne renvoie Result ou Result<T>, pas {type.Name}.");
    }
}
