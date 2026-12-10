using BuildingBlocks.Application;
using BuildingBlocks.Application.Abstractions;
using BuildingBlocks.Application.Behaviors;
using BuildingBlocks.Application.Messaging;
using BuildingBlocks.Application.Securite;
using BuildingBlocks.Domain.Results;
using FluentValidation;
using Microsoft.Extensions.DependencyInjection;

namespace BuildingBlocks.UnitTests;

public sealed class MediatorTests
{
    [Fact]
    public async Task Une_commande_reussie_enregistre_l_unite_de_travail()
    {
        var (sender, unitOfWork) = Build();

        var result = await sender.Send(new CreerClasse("6e A"), TestContext.Current.CancellationToken);

        result.IsSuccess.ShouldBeTrue();
        result.Value.ShouldBe("6e A");
        unitOfWork.Saves.ShouldBe(1);
    }

    [Fact]
    public async Task Une_commande_en_echec_n_enregistre_rien()
    {
        var (sender, unitOfWork) = Build();

        var result = await sender.Send(new CreerClasse("EXISTE"), TestContext.Current.CancellationToken);

        result.IsFailure.ShouldBeTrue();
        result.Error.Type.ShouldBe(ErrorType.Conflict);
        unitOfWork.Saves.ShouldBe(0);
    }

    [Fact]
    public async Task Une_requete_invalide_leve_une_erreur_de_validation()
    {
        var (sender, unitOfWork) = Build();

        var ex = await Should.ThrowAsync<RequestValidationException>(() => sender.Send(new CreerClasse(string.Empty), TestContext.Current.CancellationToken));

        ex.Errors.ShouldContainKey(nameof(CreerClasse.Nom));
        unitOfWork.Saves.ShouldBe(0);
    }

    [Fact]
    public async Task Une_query_n_enregistre_pas()
    {
        var (sender, unitOfWork) = Build();

        var count = await sender.Send(new CompterClasses(), TestContext.Current.CancellationToken);

        count.ShouldBe(3);
        unitOfWork.Saves.ShouldBe(0);
    }

    private static (ISender Sender, FakeUnitOfWork UnitOfWork) Build()
    {
        var unitOfWork = new FakeUnitOfWork();
        var services = new ServiceCollection()
            .AddLogging()
            .AddSingleton<IUnitOfWork>(unitOfWork)
            .AddMediator(typeof(MediatorTests).Assembly);
        var provider = services.BuildServiceProvider().CreateScope().ServiceProvider;
        return (provider.GetRequiredService<ISender>(), unitOfWork);
    }

    [Public]
    [SansEcole]
    public sealed record CreerClasse(string Nom) : ICommand<Result<string>>;

    [Public]
    [SansEcole]
    public sealed record CompterClasses : IQuery<int>;

    public sealed class CreerClasseValidator : AbstractValidator<CreerClasse>
    {
        public CreerClasseValidator() => RuleFor(c => c.Nom).NotEmpty();
    }

    public sealed class CreerClasseHandler : ICommandHandler<CreerClasse, Result<string>>
    {
        public Task<Result<string>> Handle(CreerClasse request, CancellationToken cancellationToken) =>
            Task.FromResult<Result<string>>(request.Nom == "EXISTE"
                ? Error.Conflict("classe.existe", "La classe existe déjà.")
                : request.Nom);
    }

    public sealed class CompterClassesHandler : IQueryHandler<CompterClasses, int>
    {
        public Task<int> Handle(CompterClasses request, CancellationToken cancellationToken) => Task.FromResult(3);
    }

    private sealed class FakeUnitOfWork : IUnitOfWork
    {
        public int Saves { get; private set; }

        public Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
        {
            Saves++;
            return Task.FromResult(1);
        }
    }
}
