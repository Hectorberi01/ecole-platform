using VieScolaire.Application.Abstractions;

namespace VieScolaire.Tests.Application.Fakes;

public sealed class ReferentielEnMemoire : IReferentielLocal, IAlimentationReferentiel
{
    private readonly Dictionary<Guid, (Guid Employe, Guid? Utilisateur)> _affectations = [];
    private readonly Dictionary<Guid, Guid> _classes = [];

    public Task<Guid?> ClasseDeLEleveAsync(Guid eleve, CancellationToken cancellationToken) =>
        Task.FromResult(_classes.TryGetValue(eleve, out var classe) ? classe : (Guid?)null);

    public Task AffecterAsync(Guid affectation, Guid employe, Guid? utilisateur, Guid classe, string matiere, CancellationToken cancellationToken)
    {
        _affectations[affectation] = (employe, utilisateur);
        return Task.CompletedTask;
    }

    public Task RetirerAffectationAsync(Guid affectation, CancellationToken cancellationToken)
    {
        _affectations.Remove(affectation);
        return Task.CompletedTask;
    }

    public Task InscrireAsync(Guid classe, Guid eleve, CancellationToken cancellationToken)
    {
        _classes[eleve] = classe;
        return Task.CompletedTask;
    }

    public Task RetirerEleveAsync(Guid eleve, CancellationToken cancellationToken)
    {
        _classes.Remove(eleve);
        return Task.CompletedTask;
    }

    public Task<Guid?> EmployeDuCompteAsync(Guid utilisateur, CancellationToken cancellationToken) =>
        Task.FromResult(_affectations.Values.Where(a => a.Utilisateur == utilisateur).Select(a => (Guid?)a.Employe).FirstOrDefault());
}
