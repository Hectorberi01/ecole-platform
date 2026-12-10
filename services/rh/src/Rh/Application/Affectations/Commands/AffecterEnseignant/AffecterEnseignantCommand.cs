using BuildingBlocks.Application.Messaging;
using BuildingBlocks.Application.Securite;
using BuildingBlocks.Domain.Results;

namespace Rh.Application.Affectations.Commands.AffecterEnseignant;

/// <summary>Un enseignant par matière et par classe pour l'année ; il pourra saisir les notes et faire l'appel.</summary>
[Autoriser(Roles.Censeur, Roles.Directeur)]
public sealed record AffecterEnseignantCommand(Guid EmployeId, Guid ClasseId, string Matiere, Guid AnneeScolaireId) : ICommand<Result<Guid>>;
