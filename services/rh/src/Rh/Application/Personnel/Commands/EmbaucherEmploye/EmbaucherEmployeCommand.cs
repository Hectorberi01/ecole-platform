using BuildingBlocks.Application.Messaging;
using BuildingBlocks.Application.Securite;
using BuildingBlocks.Domain.Results;
using Rh.Application.Echanges;

namespace Rh.Application.Personnel.Commands.EmbaucherEmploye;

/// <summary>UtilisateurId : compte existant (Identite lui donne alors le rôle du poste).</summary>
[Autoriser(Roles.Directeur)]
public sealed record EmbaucherEmployeCommand(string Nom, string Prenoms, TypePosteDto Poste, DateOnly DateEmbauche, Guid? UtilisateurId = null) : ICommand<Result<Guid>>;
