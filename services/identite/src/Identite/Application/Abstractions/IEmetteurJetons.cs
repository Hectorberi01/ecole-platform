using BuildingBlocks.Domain;
using Identite.Domain.Comptes;
using Identite.Domain.Sessions;

namespace Identite.Application.Abstractions;

/// <summary>Jeton d'accès (JWT) valable dans une école : sub, école, rôles, session, et un claim eleve par enfant suivi dans cette école (portée parent).</summary>
public interface IEmetteurJetons
{
    JetonAcces Emettre(Utilisateur utilisateur, EcoleId? ecole, IReadOnlyCollection<string> roles, SessionId session);
}
