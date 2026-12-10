using BuildingBlocks.Application.Messaging;
using BuildingBlocks.Application.Securite;
using BuildingBlocks.Domain.Results;

namespace VieScolaire.Application.Presences.Commands.SignalerRetard;

/// <summary>Le surveillant signale un élève arrivé en retard. Après l'appel, son absence est retirée.</summary>
[Autoriser(Roles.Surveillant)]
public sealed record SignalerRetardCommand(Guid SeanceId, Guid EleveId, int MinutesRetard) : ICommand<Result>;
