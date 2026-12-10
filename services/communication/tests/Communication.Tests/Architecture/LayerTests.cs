using System.Reflection;
using BuildingBlocks.Application.Lecture;
using BuildingBlocks.Application.Messaging;
using BuildingBlocks.Domain;
using FluentValidation;
using NetArchTest.Rules;

namespace Communication.Tests.Architecture;

/// <summary>Règles de couches du service, vérifiées par namespace : un seul projet de code + Contracts.</summary>
public sealed class LayerTests
{
    private const string Service = "Communication";

    private static readonly Assembly ServiceAssembly = typeof(AssemblyMarker).Assembly;
    private static readonly Assembly ContractsAssembly = typeof(Contracts.AssemblyMarker).Assembly;

    private static readonly string[] BriquesTechniques =
        ["BuildingBlocks.Persistence", "BuildingBlocks.Messaging", "BuildingBlocks.Tenancy", "BuildingBlocks.Web", "BuildingBlocks.Adapters"];

    [Fact]
    public void Domain_ne_depend_que_de_building_blocks_domain() =>
        Assert(Types.InAssembly(ServiceAssembly).That().ResideInNamespace($"{Service}.Domain")
            .Should().OnlyHaveDependenciesOn("System", "Microsoft.CodeAnalysis", $"{Service}.Domain", "BuildingBlocks.Domain"));

    [Fact]
    public void Application_ne_depend_que_du_domaine_et_des_contrats() =>
        Assert(Types.InAssembly(ServiceAssembly).That().ResideInNamespace($"{Service}.Application")
            .ShouldNot().HaveDependencyOnAny($"{Service}.Infrastructure", $"{Service}.Api", "Microsoft.EntityFrameworkCore", "Confluent.Kafka", "Microsoft.AspNetCore"));

    /// <summary>Les briques techniques (EF, Kafka, HTTP, Redis, MinIO) restent derrière les ports de BuildingBlocks.Application.</summary>
    [Fact]
    public void Application_ne_depend_pas_des_briques_techniques() =>
        Assert(Types.InAssembly(ServiceAssembly).That().ResideInNamespace($"{Service}.Application")
            .ShouldNot().HaveDependencyOnAny(BriquesTechniques));

    /// <summary>DDD : un dépôt par agrégat. Chaque dépôt n'ajoute qu'un seul type, et c'est une racine d'agrégat.</summary>
    [Fact]
    public void Un_depot_ne_sert_qu_un_agregat()
    {
        var fautifs = ServiceAssembly.GetTypes()
            .Where(t => t.IsInterface && t.Name.EndsWith("Repository", StringComparison.Ordinal))
            .Select(t => (Depot: t, Agregats: t.GetMethods().Where(m => m.Name == "Add").Select(m => m.GetParameters()[0].ParameterType).Distinct().ToList()))
            .Where(d => d.Agregats.Count > 1 || d.Agregats.Exists(a => !EstRacineDAgregat(a)))
            .Select(d => d.Depot.Name)
            .ToList();

        fautifs.ShouldBeEmpty();
    }

    [Fact]
    public void Api_ne_depend_pas_du_domaine() =>
        Assert(Types.InAssembly(ServiceAssembly).That().ResideInNamespace($"{Service}.Api")
            .ShouldNot().HaveDependencyOn($"{Service}.Domain"));

    /// <summary>Commandes et requêtes forment le contrat HTTP : aucun enum du domaine n'y apparaît (enums de l'API dans Application/Echanges).</summary>
    [Fact]
    public void Les_commandes_et_requetes_n_exposent_pas_d_enum_du_domaine()
    {
        var fautifs = ServiceAssembly.GetTypes()
            .Where(t => t.GetInterfaces().Any(i => i.IsGenericType && i.GetGenericTypeDefinition() == typeof(IRequest<>)))
            .SelectMany(t => EnumsDuDomaine(t, []).Select(e => $"{t.Name} -> {e.Name}"))
            .ToList();

        fautifs.ShouldBeEmpty();
    }

    /// <summary>ADR 0004 : une liste, un fichier ou une pagination reçus ont un validateur de forme ({Cas}Validator).</summary>
    [Fact]
    public void Les_listes_fichiers_et_paginations_recus_ont_un_validateur()
    {
        var validees = ServiceAssembly.GetTypes()
            .SelectMany(t => t.GetInterfaces())
            .Where(i => i.IsGenericType && i.GetGenericTypeDefinition() == typeof(IValidator<>))
            .Select(i => i.GenericTypeArguments[0])
            .ToHashSet();

        var fautifs = ServiceAssembly.GetTypes()
            .Where(t => !t.IsAbstract && t.GetInterfaces().Any(i => i.IsGenericType && i.GetGenericTypeDefinition() == typeof(IRequest<>)))
            .Where(t => t.GetProperties(BindingFlags.Public | BindingFlags.Instance).Any(p => DemandeUnControleDeForme(p.PropertyType)))
            .Where(t => !validees.Contains(t))
            .Select(t => t.Name)
            .ToList();

        fautifs.ShouldBeEmpty();
    }

    [Fact]
    public void Infrastructure_ne_depend_pas_de_l_api() =>
        Assert(Types.InAssembly(ServiceAssembly).That().ResideInNamespace($"{Service}.Infrastructure")
            .ShouldNot().HaveDependencyOnAny($"{Service}.Api"));

    [Fact]
    public void Contracts_ne_depend_de_rien() =>
        Assert(Types.InAssembly(ContractsAssembly).Should().OnlyHaveDependenciesOn("System", "Microsoft.CodeAnalysis", $"{Service}.Contracts"));

    [Fact]
    public void Un_service_ne_reference_que_les_contracts_des_autres_services()
    {
        var autresServices = ServicesDuDepot().Where(s => s != Service).ToHashSet(StringComparer.Ordinal);

        var assemblies = ServiceAssembly.GetReferencedAssemblies().Select(a => a.Name ?? string.Empty).Where(autresServices.Contains);
        var types = Types.InAssembly(ServiceAssembly).ShouldNot().HaveDependencyOnAny([.. autresServices.SelectMany(CouchesDe)]).GetResult().FailingTypeNames ?? [];

        assemblies.ShouldBeEmpty();
        types.ShouldBeEmpty();
    }

    private static IEnumerable<string> CouchesDe(string service) =>
        new[] { "Domain", "Application", "Infrastructure", "Api" }.Select(couche => $"{service}.{couche}");

    private static IEnumerable<Type> EnumsDuDomaine(Type type, HashSet<Type> vus)
    {
        var t = Nullable.GetUnderlyingType(type) ?? (type.IsArray ? type.GetElementType()! : type);
        if (!vus.Add(t))
        {
            return [];
        }

        if (t.IsEnum)
        {
            return t.Namespace?.StartsWith($"{Service}.Domain", StringComparison.Ordinal) == true ? [t] : [];
        }

        var proprietes = t.Assembly == ServiceAssembly ? t.GetProperties(BindingFlags.Public | BindingFlags.Instance).Select(p => p.PropertyType) : [];
        return t.GenericTypeArguments.Concat(proprietes).SelectMany(sous => EnumsDuDomaine(sous, vus)).ToList();
    }

    private static bool DemandeUnControleDeForme(Type type) =>
        type.IsArray
        || type == typeof(Pagination)
        || typeof(Stream).IsAssignableFrom(type)
        || (type.IsGenericType && type.GetGenericTypeDefinition() is var generique
            && (generique == typeof(IReadOnlyList<>) || generique == typeof(IReadOnlyCollection<>) || generique == typeof(List<>) || generique == typeof(IEnumerable<>)));

    private static bool EstRacineDAgregat(Type type)
    {
        for (var parent = type.BaseType; parent is not null; parent = parent.BaseType)
        {
            if (parent.IsGenericType && parent.GetGenericTypeDefinition() == typeof(AggregateRoot<>))
            {
                return true;
            }
        }

        return false;
    }

    private static void Assert(ConditionList conditions) => (conditions.GetResult().FailingTypeNames ?? []).ShouldBeEmpty();

    /// <summary>Projets de code des services (services/*/src/*, hors src/Contracts), trouvés depuis le dossier du test.</summary>
    private static IEnumerable<string> ServicesDuDepot()
    {
        for (var dir = new DirectoryInfo(AppContext.BaseDirectory); dir is not null; dir = dir.Parent)
        {
            var services = new DirectoryInfo(Path.Combine(dir.FullName, "services"));
            if (services.Exists && File.Exists(Path.Combine(dir.FullName, "EcolePlatform.sln")))
            {
                return services.GetDirectories()
                    .Select(s => new DirectoryInfo(Path.Combine(s.FullName, "src")))
                    .Where(src => src.Exists)
                    .SelectMany(src => src.GetDirectories())
                    .Select(d => d.Name).Where(n => n != "Contracts").ToList();
            }
        }

        return [];
    }
}
