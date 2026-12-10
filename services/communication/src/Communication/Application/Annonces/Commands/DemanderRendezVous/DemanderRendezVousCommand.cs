using BuildingBlocks.Application.Messaging;
using BuildingBlocks.Application.Securite;
using BuildingBlocks.Domain.Results;

namespace Communication.Application.Annonces.Commands.DemanderRendezVous;

/// <summary>Parent ou personnel demande un rendez-vous à un interlocuteur de l'école, au sujet d'un élève éventuellement.</summary>
[Autoriser(Roles.Parent)]
public sealed record DemanderRendezVousCommand(Guid Interlocuteur, string Objet, DateTimeOffset Debut, TimeSpan Duree, Guid? Eleve = null) : ICommand<Result<Guid>>;
