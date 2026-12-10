using BuildingBlocks.Application.Messaging;
using BuildingBlocks.Application.Securite;
using BuildingBlocks.Domain.Results;

namespace Scolarite.Application.Mobilite.Commands.CloturerTransfert;

/// <summary>
/// Interne (EleveLibere, au nom de l'école d'origine) : dossier et état civil transmis, inscription transférée, départ.
/// Ne touche que l'école d'origine ; l'accueil suit sur DossierTransfere, au nom de l'école d'accueil. Idempotente.
/// </summary>
[Autoriser(Systeme = true)]
public sealed record CloturerTransfertCommand(Guid DemandeTransfertId) : ICommand<Result>;
