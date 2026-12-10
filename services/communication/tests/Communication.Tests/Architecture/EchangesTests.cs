using System.Reflection;
using Communication.Application.Echanges;

namespace Communication.Tests.Architecture;

/// <summary>Chaque enum exposé par l'API se traduit vers le domaine et retour, sans valeur oubliée d'un côté ou de l'autre.</summary>
public sealed class EchangesTests
{
    private static readonly MethodInfo[] Conversions = typeof(ConversionsEchanges).GetMethods(BindingFlags.Public | BindingFlags.Static);

    [Fact]
    public void Chaque_enum_de_l_api_couvre_exactement_celui_du_domaine()
    {
        var enumsApi = typeof(ConversionsEchanges).Assembly.GetTypes()
            .Where(t => t.IsEnum && t.Namespace == typeof(ConversionsEchanges).Namespace)
            .ToList();
        enumsApi.ShouldNotBeEmpty();

        foreach (var enumApi in enumsApi)
        {
            var versDomaine = Conversion(nameof(ConversionsEchanges.VersDomaine), enumApi);
            var enumDomaine = versDomaine.ReturnType;
            var versApi = Conversion(nameof(ConversionsEchanges.VersDto), enumDomaine);

            var traduites = Enum.GetValues(enumApi).Cast<object>().Select(v => versDomaine.Invoke(null, [v])!).ToList();
            traduites.ShouldBe(Enum.GetValues(enumDomaine).Cast<object>(), ignoreOrder: true, customMessage: enumApi.Name);

            foreach (var valeur in Enum.GetValues(enumDomaine))
            {
                versDomaine.Invoke(null, [versApi.Invoke(null, [valeur])]).ShouldBe(valeur, enumDomaine.Name);
            }
        }
    }

    private static MethodInfo Conversion(string nom, Type source) =>
        Conversions.Single(m => m.Name == nom && m.GetParameters()[0].ParameterType == source);
}
