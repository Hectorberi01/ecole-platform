using BuildingBlocks.Application.Messaging;
using BuildingBlocks.Application.Securite;
using BuildingBlocks.Domain.Results;
using Communication.Application.Echanges;

namespace Communication.Application.Modeles.Commands.ModifierModeleMessage;

/// <summary>Texte de l'école pour un événement et une langue ; variables entre doubles accolades, ex. {{eleve}}.</summary>
[Autoriser(Roles.Directeur)]
public sealed record ModifierModeleMessageCommand(EvenementDeclencheurDto Evenement, LangueDto Langue, string Contenu) : ICommand<Result>;
