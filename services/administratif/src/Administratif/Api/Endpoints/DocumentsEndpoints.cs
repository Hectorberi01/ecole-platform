using Administratif.Application.Cartes.Commands.EmettreCarteEleve;
using Administratif.Application.Cartes.Commands.RevoquerCarte;
using Administratif.Application.Cartes.Queries.CartesAnnee;
using Administratif.Application.Documents.Commands.AnnulerDocument;
using Administratif.Application.Documents.Commands.DelivrerDocument;
using Administratif.Application.Documents.Commands.DemanderDocument;
using Administratif.Application.Documents.Commands.RefuserDemande;
using Administratif.Application.Documents.Queries.DocumentsEleve;
using Administratif.Application.Documents.Queries.RegistreDocuments;
using Administratif.Application.Documents.Queries.TelechargerDocument;
using Administratif.Application.Documents.Queries.VerifierDocument;
using BuildingBlocks.Application.Messaging;
using BuildingBlocks.Web.Api;

namespace Administratif.Api.Endpoints;

internal static class DocumentsEndpoints
{
    public static void MapDocumentsEndpoints(this RouteGroupBuilder api)
    {
        var documents = api.SousDomaine("Documents");

        documents.MapPost("/demandes-documents", (DemanderDocumentCommand body, ISender sender, CancellationToken ct) =>
                sender.Send(body, ct).Cree(id => $"/api/administratif/v1/demandes-documents/{id}"))
            .Pour<DemanderDocumentCommand>();

        documents.MapPost("/demandes-documents/{id:guid}/delivrance", (Guid id, ISender sender, CancellationToken ct) =>
                sender.Send(new DelivrerDocumentCommand(id), ct).Ok())
            .Pour<DelivrerDocumentCommand>();

        // PDF du document délivré.
        documents.MapGet("/eleves/{eleveId:guid}/documents", (Guid eleveId, ISender sender, CancellationToken ct) => sender.Send(new DocumentsEleveQuery(eleveId), ct).Ok())
            .Pour<DocumentsEleveQuery>();

        documents.MapGet("/documents/{id:guid}", (Guid id, ISender sender, CancellationToken ct) => sender.Send(new TelechargerDocumentQuery(id), ct).Fichier())
            .Pour<TelechargerDocumentQuery>();

        documents.MapPost("/documents/{id:guid}/annulation", (Guid id, MotifRequete body, ISender sender, CancellationToken ct) =>
                sender.Send(new AnnulerDocumentCommand(id, body.Motif), ct).SansContenu())
            .Pour<AnnulerDocumentCommand>();

        documents.MapGet("/documents/verification/{jeton}", (string jeton, ISender sender, CancellationToken ct) => sender.Send(new VerifierDocumentQuery(jeton), ct).Ok())
            .Pour<VerifierDocumentQuery>();

        documents.MapPost("/eleves/{eleveId:guid}/cartes", (Guid eleveId, CarteRequete body, ISender sender, CancellationToken ct) =>
                sender.Send(new EmettreCarteEleveCommand(eleveId, body.AnneeScolaireId, body.Photo), ct).Cree(id => $"/api/administratif/v1/cartes/{id}"))
            .Pour<EmettreCarteEleveCommand>();

        documents.MapPost("/demandes-documents/{id:guid}/refus", (Guid id, MotifRequete body, ISender sender, CancellationToken ct) =>
                sender.Send(new RefuserDemandeCommand(id, body.Motif), ct).SansContenu())
            .Pour<RefuserDemandeCommand>();

        // Registre de l'école : demandes et documents délivrés.
        documents.MapGet("/documents", (ISender sender, CancellationToken ct) => sender.Send(new RegistreDocumentsQuery(), ct).Ok())
            .Pour<RegistreDocumentsQuery>();

        documents.MapGet("/cartes", (Guid anneeScolaireId, ISender sender, CancellationToken ct) => sender.Send(new CartesAnneeQuery(anneeScolaireId), ct).Ok())
            .Pour<CartesAnneeQuery>();

        documents.MapPost("/eleves/{eleveId:guid}/cartes/revocation", (Guid eleveId, AnneeRequete body, ISender sender, CancellationToken ct) =>
                sender.Send(new RevoquerCarteCommand(eleveId, body.AnneeScolaireId), ct).SansContenu())
            .Pour<RevoquerCarteCommand>();
    }
}
