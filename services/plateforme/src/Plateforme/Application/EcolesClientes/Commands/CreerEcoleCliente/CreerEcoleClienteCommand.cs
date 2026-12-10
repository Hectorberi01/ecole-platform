using BuildingBlocks.Application.Messaging;
using BuildingBlocks.Application.Securite;
using BuildingBlocks.Domain.Results;

namespace Plateforme.Application.EcolesClientes.Commands.CreerEcoleCliente;

/// <summary>Nouveau prospect. Pays : code ISO à 2 lettres (UEMOA).</summary>
[Autoriser(Roles.AdminPlateforme)]
[SansEcole]
public sealed record CreerEcoleClienteCommand(string Nom, string Ville, string Pays, string NomContact, string FonctionContact, string TelephoneContact)
    : ICommand<Result<Guid>>;
