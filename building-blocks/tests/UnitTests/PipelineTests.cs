using BuildingBlocks.Application;
using BuildingBlocks.Application.HorsLigne;
using BuildingBlocks.Application.Messaging;
using BuildingBlocks.Application.Securite;
using BuildingBlocks.Domain.Results;
using BuildingBlocks.Testing;
using Microsoft.Extensions.DependencyInjection;

namespace BuildingBlocks.UnitTests;

public sealed class PipelineTests : IDisposable
{
    private static readonly Guid Ecole = Guid.CreateVersion7();

    private readonly ApplicationDeTest _application = new(
        s => s.AddMediator(typeof(PipelineTests).Assembly),
        s => s.AddSingleton<Compteur>(),
        DateTimeOffset.UnixEpoch);

    public void Dispose() => _application.Dispose();

    [Fact]
    public async Task Une_requete_sans_attribut_est_refusee_par_defaut()
    {
        _application.Utilisateur.Devient(Ecole, Roles.Directeur);

        await Should.ThrowAsync<AccesRefuseException>(() => _application.Envoyer(new SansRegle()));
    }

    [Fact]
    public async Task Un_role_absent_est_refuse_et_un_role_present_passe()
    {
        _application.Utilisateur.Devient(Ecole, Roles.Parent);
        (await Should.ThrowAsync<AccesRefuseException>(() => _application.Envoyer(new ReserveeAuDirecteur()))).Authentifie.ShouldBeTrue();

        _application.Utilisateur.Devient(Ecole, Roles.Directeur);
        (await _application.Envoyer(new ReserveeAuDirecteur())).IsSuccess.ShouldBeTrue();
    }

    [Fact]
    public async Task Un_appel_anonyme_est_refuse_comme_non_authentifie()
    {
        _application.Utilisateur.Devient(Ecole);
        _application.Utilisateur.Id = null;

        (await Should.ThrowAsync<AccesRefuseException>(() => _application.Envoyer(new ReserveeAuDirecteur()))).Authentifie.ShouldBeFalse();
    }

    [Fact]
    public async Task Le_systeme_n_envoie_que_les_requetes_qui_le_permettent()
    {
        _application.Utilisateur.DevientSysteme(Ecole);

        await Should.ThrowAsync<AccesRefuseException>(() => _application.Envoyer(new ReserveeAuDirecteur()));
        (await _application.Envoyer(new PermiseAuSysteme())).IsSuccess.ShouldBeTrue();
    }

    [Fact]
    public async Task Une_requete_d_ecole_sans_ecole_selectionnee_est_refusee()
    {
        _application.Utilisateur.Devient(null, Roles.Directeur);

        await Should.ThrowAsync<EcoleRequiseException>(() => _application.Envoyer(new ReserveeAuDirecteur()));
        (await _application.Envoyer(new PubliqueSansEcole())).IsSuccess.ShouldBeTrue();
    }

    [Fact]
    public async Task Une_commande_hors_ligne_rejouee_ne_s_applique_qu_une_fois()
    {
        _application.Utilisateur.Devient(Ecole, Roles.Enseignant);
        var commande = new SaisieHorsLigne(Guid.CreateVersion7(), DateTimeOffset.UnixEpoch);

        var premiere = await _application.Envoyer(commande);
        var rejouee = await _application.Envoyer(commande);

        _application.Service<Compteur>().Valeur.ShouldBe(1);
        rejouee.Value.ShouldBe(premiere.Value);
    }

    [Fact]
    public async Task Une_commande_reussie_enregistre_l_unite_de_travail_une_requete_non()
    {
        _application.Utilisateur.Devient(Ecole, Roles.Enseignant);

        await _application.Envoyer(new SaisieHorsLigne(Guid.CreateVersion7(), DateTimeOffset.UnixEpoch));
        await _application.Envoyer(new PubliqueSansEcole());

        _application.Service<UniteDeTravailEnMemoire>().Enregistrements.ShouldBe(1);
    }

    public sealed class Compteur
    {
        public int Valeur { get; set; }
    }

    public sealed record SansRegle : IQuery<Result>;

    [Autoriser(Roles.Directeur)]
    public sealed record ReserveeAuDirecteur : IQuery<Result>;

    [Autoriser(Roles.Directeur, Systeme = true)]
    public sealed record PermiseAuSysteme : ICommand<Result>;

    [Public]
    [SansEcole]
    public sealed record PubliqueSansEcole : IQuery<Result>;

    [Autoriser(Roles.Enseignant)]
    public sealed record SaisieHorsLigne(Guid IdentifiantClient, DateTimeOffset SaisieLe) : ICommand<Result<int>>, ICommandeHorsLigne;

    internal sealed class Handlers(Compteur compteur) :
        IQueryHandler<SansRegle, Result>,
        IQueryHandler<ReserveeAuDirecteur, Result>,
        ICommandHandler<PermiseAuSysteme, Result>,
        IQueryHandler<PubliqueSansEcole, Result>,
        ICommandHandler<SaisieHorsLigne, Result<int>>
    {
        public Task<Result> Handle(SansRegle request, CancellationToken cancellationToken) => Task.FromResult(Result.Success());

        public Task<Result> Handle(ReserveeAuDirecteur request, CancellationToken cancellationToken) => Task.FromResult(Result.Success());

        public Task<Result> Handle(PermiseAuSysteme request, CancellationToken cancellationToken) => Task.FromResult(Result.Success());

        public Task<Result> Handle(PubliqueSansEcole request, CancellationToken cancellationToken) => Task.FromResult(Result.Success());

        public Task<Result<int>> Handle(SaisieHorsLigne request, CancellationToken cancellationToken)
        {
            compteur.Valeur++;
            return Task.FromResult<Result<int>>(41 + compteur.Valeur);
        }
    }
}
