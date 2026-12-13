using BuildingBlocks.Application.Messaging;
using BuildingBlocks.Application.Securite;
using BuildingBlocks.Domain.Results;

namespace Identite.Application.Comptes.Commands.AmorcerAdministrateurPlateforme;

/// <summary>Premier administrateur plateforme, créé par le job de migration. Sans effet si l'e-mail existe déjà.</summary>
[Autoriser(Roles.AdminPlateforme, Systeme = true)]
[SansEcole]
public sealed record AmorcerAdministrateurPlateformeCommand(string Nom, string Email, string MotDePasse) : ICommand<Result>;
