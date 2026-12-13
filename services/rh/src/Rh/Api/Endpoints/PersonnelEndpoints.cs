using BuildingBlocks.Application.Messaging;
using BuildingBlocks.Web.Api;
using Rh.Application.Affectations.Commands.AffecterEnseignant;
using Rh.Application.Affectations.Commands.RetirerAffectation;
using Rh.Application.Affectations.Queries.ListeAffectations;
using Rh.Application.Contrats.Commands.SignerContrat;
using Rh.Application.Contrats.Commands.TerminerContrat;
using Rh.Application.Personnel.Commands.EmbaucherEmploye;
using Rh.Application.Personnel.Commands.EnregistrerSortie;
using Rh.Application.Personnel.Queries.DossiersPersonnel;
using Rh.Application.Personnel.Queries.ListePersonnel;

namespace Rh.Api.Endpoints;

internal static class PersonnelEndpoints
{
    public static void MapPersonnelEndpoints(this RouteGroupBuilder api)
    {
        var personnel = api.SousDomaine("Personnel");

        personnel.MapGet("/affectations", (Guid? anneeId, ISender sender, CancellationToken ct) => sender.Send(new ListeAffectationsQuery(anneeId), ct).Ok())
            .Pour<ListeAffectationsQuery>();

        personnel.MapGet("/personnel/dossiers", (ISender sender, CancellationToken ct) => sender.Send(new DossiersPersonnelQuery(), ct).Ok())
            .Pour<DossiersPersonnelQuery>();

        personnel.MapPost("/employes", (EmbaucherEmployeCommand body, ISender sender, CancellationToken ct) =>
                sender.Send(body, ct).Cree(id => $"/api/rh/v1/employes/{id}"))
            .Pour<EmbaucherEmployeCommand>();

        personnel.MapGet("/employes", (bool? actifs, ISender sender, CancellationToken ct) => sender.Send(new ListePersonnelQuery(actifs ?? true), ct).Ok())
            .Pour<ListePersonnelQuery>();

        personnel.MapPost("/employes/{id:guid}/sortie", (Guid id, SortieRequete body, ISender sender, CancellationToken ct) =>
                sender.Send(new EnregistrerSortieCommand(id, body.DateSortie), ct).SansContenu())
            .Pour<EnregistrerSortieCommand>();

        personnel.MapPost("/employes/{id:guid}/contrats", (Guid id, ContratRequete body, ISender sender, CancellationToken ct) =>
                sender.Send(new SignerContratCommand(id, body.Type, body.Debut, body.Fin, body.SalaireMensuel, body.TauxHoraire), ct)
                    .Cree(contrat => $"/api/rh/v1/contrats/{contrat}"))
            .Pour<SignerContratCommand>();

        personnel.MapPost("/contrats/{id:guid}/fin", (Guid id, FinRequete body, ISender sender, CancellationToken ct) =>
                sender.Send(new TerminerContratCommand(id, body.Fin), ct).SansContenu())
            .Pour<TerminerContratCommand>();

        personnel.MapPost("/affectations", (AffecterEnseignantCommand body, ISender sender, CancellationToken ct) =>
                sender.Send(body, ct).Cree(id => $"/api/rh/v1/affectations/{id}"))
            .Pour<AffecterEnseignantCommand>();

        personnel.MapDelete("/affectations/{id:guid}", (Guid id, ISender sender, CancellationToken ct) => sender.Send(new RetirerAffectationCommand(id), ct).SansContenu())
            .Pour<RetirerAffectationCommand>();
    }
}
