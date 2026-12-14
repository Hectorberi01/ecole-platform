using BuildingBlocks.Application.Messaging;
using BuildingBlocks.Web.Api;
using Identite.Application.Autorisations.Commands.AttribuerRole;
using Identite.Application.Autorisations.Commands.RetirerRole;
using Identite.Application.Comptes.Commands.CreerCompteEleve;
using Identite.Application.Comptes.Commands.CreerComptePersonnel;
using Identite.Application.Comptes.Commands.DebloquerUtilisateur;
using Identite.Application.Comptes.Commands.DesactiverCompte;
using Identite.Application.Comptes.Commands.ReactiverCompte;
using Identite.Application.Comptes.Commands.ReinitialiserMotDePasse;
using Identite.Application.Comptes.Queries.ListerInterlocuteurs;
using Identite.Application.Comptes.Queries.ListerUtilisateursEcole;

namespace Identite.Api.Endpoints;

internal static class UtilisateursEndpoints
{
    public static void MapUtilisateursEndpoints(this RouteGroupBuilder api)
    {
        var utilisateurs = api.SousDomaine("Utilisateurs").MapGroup("/utilisateurs");

        utilisateurs.MapGet(string.Empty, ([AsParameters] PageDemandee page, string? q, string? role, ISender sender, CancellationToken ct) =>
                sender.Send(new ListerUtilisateursEcoleQuery(page.Pagination, q, role), ct).Pagine())
            .Pour<ListerUtilisateursEcoleQuery>();

        utilisateurs.MapGet("/interlocuteurs", (ISender sender, CancellationToken ct) => sender.Send(new ListerInterlocuteursQuery(), ct).Ok())
            .Pour<ListerInterlocuteursQuery>();

        utilisateurs.MapPost(string.Empty, (CreerComptePersonnelCommand body, ISender sender, CancellationToken ct) =>
                sender.Send(body, ct).Cree(id => $"/api/identite/v1/utilisateurs/{id}"))
            .Pour<CreerComptePersonnelCommand>();

        utilisateurs.MapPost("/eleves", (CreerCompteEleveCommand body, ISender sender, CancellationToken ct) =>
                sender.Send(body, ct).Cree(id => $"/api/identite/v1/utilisateurs/{id}"))
            .Pour<CreerCompteEleveCommand>();

        utilisateurs.MapPost("/{id:guid}/roles", (Guid id, AttribuerRoleRequete body, ISender sender, CancellationToken ct) =>
                sender.Send(new AttribuerRoleCommand(id, body.Role, body.ClasseId), ct).Cree(attribution => $"/api/identite/v1/utilisateurs/{id}/roles/{attribution}"))
            .Pour<AttribuerRoleCommand>();

        utilisateurs.MapDelete("/{id:guid}/roles/{attributionId:guid}", (Guid id, Guid attributionId, ISender sender, CancellationToken ct) =>
                sender.Send(new RetirerRoleCommand(id, attributionId), ct).SansContenu())
            .Pour<RetirerRoleCommand>();

        utilisateurs.MapPost("/{id:guid}/mot-de-passe/reinitialisation", (Guid id, ISender sender, CancellationToken ct) =>
                sender.Send(new ReinitialiserMotDePasseCommand(id), ct).Ok())
            .Pour<ReinitialiserMotDePasseCommand>();

        utilisateurs.MapPost("/{id:guid}/desactivation", (Guid id, ISender sender, CancellationToken ct) => sender.Send(new DesactiverCompteCommand(id), ct).SansContenu())
            .Pour<DesactiverCompteCommand>();

        utilisateurs.MapPost("/{id:guid}/reactivation", (Guid id, ISender sender, CancellationToken ct) => sender.Send(new ReactiverCompteCommand(id), ct).SansContenu())
            .Pour<ReactiverCompteCommand>();

        utilisateurs.MapPost("/{id:guid}/deblocage", (Guid id, ISender sender, CancellationToken ct) => sender.Send(new DebloquerUtilisateurCommand(id), ct).SansContenu())
            .Pour<DebloquerUtilisateurCommand>();
    }
}
