using Communication.Application.Abstractions;

namespace Communication.Tests.Application.Fakes;

public sealed class AnnuaireEnMemoire : IAnnuaireContacts
{
    public Dictionary<Guid, Contact> Contacts { get; } = [];

    public Dictionary<Guid, List<Guid>> ParentsParEleve { get; } = [];

    public List<Guid> Direction { get; } = [];

    public Task<Contact?> ContactAsync(Guid utilisateur, CancellationToken cancellationToken) => Task.FromResult(Contacts.GetValueOrDefault(utilisateur));

    public Task<IReadOnlyList<Contact>> ParentsDeLEleveAsync(Guid eleve, CancellationToken cancellationToken) =>
        Task.FromResult<IReadOnlyList<Contact>>(ParentsParEleve.GetValueOrDefault(eleve, []).Select(p => Contacts[p]).ToList());

    public Task<IReadOnlyList<Contact>> ParentsDeLaClasseAsync(Guid classe, CancellationToken cancellationToken) =>
        Task.FromResult<IReadOnlyList<Contact>>(Contacts.Values.ToList());

    public Task<IReadOnlyList<Contact>> DirectionAsync(CancellationToken cancellationToken) =>
        Task.FromResult<IReadOnlyList<Contact>>(Direction.Select(d => Contacts[d]).ToList());

    public Task<IReadOnlyCollection<Guid>> ParentsAvecCompteAsync(IReadOnlyCollection<Guid> utilisateurs, CancellationToken cancellationToken) =>
        Task.FromResult<IReadOnlyCollection<Guid>>(ParentsParEleve.Values.SelectMany(p => p).Where(utilisateurs.Contains).Distinct().ToList());

    public Task<string?> NomEleveAsync(Guid eleve, CancellationToken cancellationToken) => Task.FromResult<string?>("Afi Houngbédji");
}
