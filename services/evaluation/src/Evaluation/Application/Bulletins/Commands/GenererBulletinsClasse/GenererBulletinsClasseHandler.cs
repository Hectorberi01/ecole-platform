using BuildingBlocks.Application.Messaging;
using BuildingBlocks.Application.Securite;
using BuildingBlocks.Domain;
using BuildingBlocks.Domain.Results;
using Evaluation.Application.Abstractions;
using Evaluation.Domain.Bulletins;
using Evaluation.Domain.Calcul;

namespace Evaluation.Application.Bulletins.Commands.GenererBulletinsClasse;

internal sealed class GenererBulletinsClasseHandler(
    IReferentielLocal referentiel,
    IPlanEvaluationRepository plans,
    IEvaluationRepository evaluations,
    IBulletinRepository bulletins,
    IUtilisateurCourant courant) : ICommandHandler<GenererBulletinsClasseCommand, Result<int>>
{
    // Paramètre d'école à venir : deux décimales, arrondi au plus proche.
    private static readonly RegleArrondi Regle = RegleArrondi.Depuis(2, ModeArrondi.AuPlusProche).Value;

    public async Task<Result<int>> Handle(GenererBulletinsClasseCommand request, CancellationToken cancellationToken)
    {
        var classe = await referentiel.ClasseAsync(request.ClasseId, cancellationToken);
        if (classe is null)
        {
            return EvaluationErrors.ClasseInconnue;
        }

        var plan = await plans.PourAsync(classe.AnneeScolaire, classe.Niveau, classe.Serie, cancellationToken);
        if (plan is null)
        {
            return EvaluationErrors.PlanIntrouvable;
        }

        var publiees = (await evaluations.DeLaClasseAsync(request.ClasseId, request.PeriodeId, cancellationToken)).Where(e => e.EstPubliee).ToList();
        var eleves = await referentiel.ElevesAsync(request.ClasseId, cancellationToken);
        var lignes = eleves.ToDictionary(e => e, _ => new List<LigneCalculee>());
        foreach (var matiere in plan.Matieres)
        {
            var notes = publiees.Where(e => e.Matiere == matiere.Code).ToList();
            var moyennes = eleves.ToDictionary(e => e, e => CalculateurMoyennes.MoyenneMatiere(e, notes, plan.Poids, Regle));
            var rangs = CalculateurMoyennes.Rangs(moyennes.Where(m => m.Value is not null).ToDictionary(m => m.Key, m => m.Value!));
            foreach (var eleve in eleves)
            {
                lignes[eleve].Add(new LigneCalculee(matiere.Code, matiere.Libelle, matiere.Coefficient, moyennes[eleve], rangs.GetValueOrDefault(eleve)));
            }
        }

        var generales = eleves.ToDictionary(e => e, e => CalculateurMoyennes.MoyenneGenerale(lignes[e].Select(l => (l.Moyenne, l.Coefficient)), Regle));
        var rangsGeneraux = CalculateurMoyennes.Rangs(generales.Where(g => g.Value is not null).ToDictionary(g => g.Key, g => g.Value!));
        var dejaFaits = (await bulletins.DeLaClasseAsync(request.ClasseId, request.PeriodeId, cancellationToken)).Select(b => b.Eleve).ToHashSet();
        var ecole = new EcoleId(courant.RequireEcoleId());
        var crees = 0;
        foreach (var eleve in eleves.Where(e => !dejaFaits.Contains(e)))
        {
            var bulletin = Bulletin.Generer(ecole, eleve, request.ClasseId, request.PeriodeId, lignes[eleve], generales[eleve], rangsGeneraux.GetValueOrDefault(eleve));
            if (bulletin.IsFailure)
            {
                return bulletin.Error;
            }

            bulletins.Add(bulletin.Value);
            crees++;
        }

        return crees;
    }
}
