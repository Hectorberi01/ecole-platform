using BuildingBlocks.Application.Messaging;
using BuildingBlocks.Web.Api;
using Scolarite.Application.Eleves.Commands.ChangerPhotoEleve;
using Scolarite.Application.Eleves.Commands.CorrigerEtatCivil;
using Scolarite.Application.Eleves.Commands.CreerEleve;
using Scolarite.Application.Eleves.Commands.DesignerContactPrincipal;
using Scolarite.Application.Eleves.Commands.DetacherTuteur;
using Scolarite.Application.Eleves.Commands.ImporterEleves;
using Scolarite.Application.Eleves.Commands.ModifierTelephoneTuteur;
using Scolarite.Application.Eleves.Commands.RattacherTuteur;
using Scolarite.Application.Eleves.Commands.RetirerPhotoEleve;
using Scolarite.Application.Eleves.Queries.ObtenirFicheEleve;
using Scolarite.Application.Eleves.Queries.ObtenirRapportImport;
using Scolarite.Application.Eleves.Queries.PhotoEleve;
using Scolarite.Application.Eleves.Queries.RechercherEleves;

namespace Scolarite.Api.Endpoints;

internal static class ElevesEndpoints
{
    public static void MapElevesEndpoints(this RouteGroupBuilder api)
    {
        var eleves = api.SousDomaine("Élèves");

        eleves.MapPost("/eleves", (CreerEleveCommand body, ISender sender, CancellationToken ct) =>
                sender.Send(body, ct).Cree(eleve => $"/api/scolarite/v1/eleves/{eleve.Id}"))
            .Pour<CreerEleveCommand>();

        eleves.MapGet("/eleves", ([AsParameters] PageDemandee page, string? q, Guid? classeId, Guid? anneeScolaireId, ISender sender, CancellationToken ct) =>
                sender.Send(new RechercherElevesQuery(page.Pagination, q, classeId, anneeScolaireId), ct).Pagine())
            .Pour<RechercherElevesQuery>();

        eleves.MapGet("/eleves/{id:guid}", (Guid id, ISender sender, CancellationToken ct) => sender.Send(new ObtenirFicheEleveQuery(id), ct).Ok())
            .Pour<ObtenirFicheEleveQuery>();

        eleves.MapPut("/eleves/{id:guid}/etat-civil", (Guid id, EtatCivilRequete body, ISender sender, CancellationToken ct) =>
                sender.Send(new CorrigerEtatCivilCommand(id, body.Nom, body.Prenoms, body.Sexe, body.DateNaissance, body.LieuNaissance), ct).SansContenu())
            .Pour<CorrigerEtatCivilCommand>();

        eleves.MapPut("/eleves/{id:guid}/contact-principal/{tuteurId:guid}", (Guid id, Guid tuteurId, ISender sender, CancellationToken ct) =>
                sender.Send(new DesignerContactPrincipalCommand(id, tuteurId), ct).SansContenu())
            .Pour<DesignerContactPrincipalCommand>();

        // Photo : multipart (champ « photo »), image servie à part pour ne pas alourdir les listes.
        eleves.MapPut("/eleves/{id:guid}/photo", async (Guid id, IFormFile photo, ISender sender, CancellationToken ct) =>
                {
                    await using var contenu = photo.OpenReadStream();
                    return await sender.Send(new ChangerPhotoEleveCommand(id, contenu, photo.FileName), ct).SansContenu();
                })
            .DisableAntiforgery()
            .Pour<ChangerPhotoEleveCommand>();

        eleves.MapDelete("/eleves/{id:guid}/photo", (Guid id, ISender sender, CancellationToken ct) => sender.Send(new RetirerPhotoEleveCommand(id), ct).SansContenu())
            .Pour<RetirerPhotoEleveCommand>();

        eleves.MapGet("/eleves/{id:guid}/photo", (Guid id, ISender sender, CancellationToken ct) => sender.Send(new PhotoEleveQuery(id), ct).Fichier())
            .Pour<PhotoEleveQuery>();

        eleves.MapPost("/eleves/{id:guid}/tuteurs", (Guid id, TuteurRequete body, ISender sender, CancellationToken ct) =>
                sender.Send(new RattacherTuteurCommand(id, body.Nom, body.Prenoms, body.Telephone, body.Lien), ct)
                    .Cree(tuteur => $"/api/scolarite/v1/eleves/{id}/tuteurs/{tuteur}"))
            .Pour<RattacherTuteurCommand>();

        eleves.MapDelete("/eleves/{id:guid}/tuteurs/{tuteurId:guid}", (Guid id, Guid tuteurId, ISender sender, CancellationToken ct) =>
                sender.Send(new DetacherTuteurCommand(id, tuteurId), ct).SansContenu())
            .Pour<DetacherTuteurCommand>();

        eleves.MapPut("/tuteurs/{tuteurId:guid}/telephone", (Guid tuteurId, TelephoneRequete body, ISender sender, CancellationToken ct) =>
                sender.Send(new ModifierTelephoneTuteurCommand(tuteurId, body.Telephone), ct).SansContenu())
            .Pour<ModifierTelephoneTuteurCommand>();

        // Fichier Excel en multipart (champ "fichier") ; le rapport reste consultable sur /imports/{id}.
        eleves.MapPost("/imports/eleves", async (IFormFile fichier, ISender sender, CancellationToken ct) =>
                {
                    await using var contenu = fichier.OpenReadStream();
                    return await sender.Send(new ImporterElevesCommand(contenu), ct).Cree(rapport => $"/api/scolarite/v1/imports/{rapport.Id}");
                })
            .DisableAntiforgery()
            .Pour<ImporterElevesCommand>();

        eleves.MapGet("/imports/{id:guid}", (Guid id, ISender sender, CancellationToken ct) => sender.Send(new ObtenirRapportImportQuery(id), ct).Ok())
            .Pour<ObtenirRapportImportQuery>();
    }
}
