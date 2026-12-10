using BuildingBlocks.Domain;
using Identite.Application.Abstractions;
using Identite.Domain.Comptes;
using Identite.Domain.Sessions;

namespace Identite.Tests.Application.Fakes;

/// <summary>Jeton lisible : sub|école|rôles.</summary>
public sealed class EmetteurDeTest(TimeProvider temps) : IEmetteurJetons
{
    public JetonAcces Emettre(Utilisateur utilisateur, EcoleId? ecole, IReadOnlyCollection<string> roles, SessionId session) =>
        new($"{utilisateur.Id.Value}|{ecole?.Value}|{string.Join(',', roles.Order(StringComparer.Ordinal))}", temps.GetUtcNow().AddMinutes(15));
}
