using BuildingBlocks.Application.Messaging;
using BuildingBlocks.Domain.Results;
using BuildingBlocks.Domain;
using Scolarite.Application.Abstractions;
using Scolarite.Application.Echanges;
using Scolarite.Domain.Referentiel;

namespace Scolarite.Application.Referentiel.Commands.CreerClasse;

internal sealed class CreerClasseHandler(IAnneeScolaireRepository annees, IClasseRepository classes, TimeProvider temps)
    : ICommandHandler<CreerClasseCommand, Result<Guid>>
{
    public async Task<Result<Guid>> Handle(CreerClasseCommand request, CancellationToken cancellationToken)
    {
        var annee = await annees.GetAsync(new AnneeScolaireId(request.AnneeScolaireId), cancellationToken);
        if (annee is null)
        {
            return ScolariteErrors.AnneeIntrouvable;
        }

        var nom = NomClasse.Depuis(request.Nom);
        var capacite = Capacite.Depuis(request.Capacite);
        if (nom.IsFailure || capacite.IsFailure)
        {
            return nom.IsFailure ? nom.Error : capacite.Error;
        }

        var classe = Classe.Creer(new EcoleId(annee.TenantId), annee.Id, request.Niveau.VersDomaine(), request.Serie?.VersDomaine(), nom.Value, capacite.Value, temps);
        if (classe.IsFailure)
        {
            return classe.Error;
        }

        classes.Add(classe.Value);
        return classe.Value.Id.Value;
    }
}
