using Evaluation.Application.Abstractions;

namespace Evaluation.Tests.Application.Fakes;

public sealed class ReferentielEnMemoire : IReferentielLocal, IAlimentationReferentiel
{
    private readonly Dictionary<Guid, ClasseLocale> _classes = [];
    private readonly HashSet<(Guid Classe, Guid Eleve)> _inscrits = [];
    private readonly Dictionary<Guid, (Guid? Utilisateur, Guid Classe, string Matiere)> _affectations = [];
    private readonly Dictionary<Guid, (Guid Ecole, Guid Eleve)> _departs = [];

    public Task EnregistrerClasseAsync(Guid classe, Guid anneeScolaire, string niveau, string? serie, CancellationToken cancellationToken)
    {
        _classes[classe] = new ClasseLocale(classe, anneeScolaire, niveau, serie);
        return Task.CompletedTask;
    }

    public Task InscrireAsync(Guid classe, Guid eleve, CancellationToken cancellationToken)
    {
        _inscrits.Add((classe, eleve));
        return Task.CompletedTask;
    }

    public Task AffecterAsync(Guid affectation, Guid? utilisateur, Guid classe, string matiere, CancellationToken cancellationToken)
    {
        _affectations[affectation] = (utilisateur, classe, matiere);
        return Task.CompletedTask;
    }

    public Task RetirerAffectationAsync(Guid affectation, CancellationToken cancellationToken)
    {
        _affectations.Remove(affectation);
        return Task.CompletedTask;
    }

    public Task EnregistrerDepartAsync(Guid demandeTransfert, Guid ecoleOrigine, Guid eleveOrigine, CancellationToken cancellationToken)
    {
        _departs[demandeTransfert] = (ecoleOrigine, eleveOrigine);
        return Task.CompletedTask;
    }

    public Task<ClasseLocale?> ClasseAsync(Guid classe, CancellationToken cancellationToken) => Task.FromResult(_classes.GetValueOrDefault(classe));

    public Task<IReadOnlyList<Guid>> ElevesAsync(Guid classe, CancellationToken cancellationToken) =>
        Task.FromResult<IReadOnlyList<Guid>>(_inscrits.Where(i => i.Classe == classe).Select(i => i.Eleve).ToList());

    public Task<bool> EstAffecteAsync(Guid utilisateur, Guid classe, string matiere, CancellationToken cancellationToken) =>
        Task.FromResult(_affectations.Values.Any(a => a.Utilisateur == utilisateur && a.Classe == classe && a.Matiere == matiere));

    public Task<(Guid Ecole, Guid Eleve)?> OrigineDuTransfertAsync(Guid demandeTransfert, CancellationToken cancellationToken) =>
        Task.FromResult(_departs.TryGetValue(demandeTransfert, out var origine) ? origine : ((Guid, Guid)?)null);
}
