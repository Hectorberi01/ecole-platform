using BuildingBlocks.Application.Abstractions;
using Identite.Contracts.V1;
using Scolarite.Contracts.V1;

namespace Finance.Infrastructure.Persistence.Projections;

/// <summary>Alimente les projections ; l'inbox enregistre (chaque traitement est idempotent).</summary>
internal sealed class ContexteScolaireProjection(FinanceDbContext db) :
    IIntegrationEventHandler<ClasseCreee>,
    IIntegrationEventHandler<AnneeScolaireOuverte>,
    IIntegrationEventHandler<EleveInscrit>,
    IIntegrationEventHandler<EleveReinscrit>,
    IIntegrationEventHandler<EleveChangeDeClasse>,
    IIntegrationEventHandler<TuteurRattache>,
    IIntegrationEventHandler<TuteurDetache>,
    IIntegrationEventHandler<EcoleCreee>
{
    public async Task HandleAsync(ClasseCreee data, IntegrationEventContext context, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(data);
        if (await db.Set<ClasseConnue>().FindAsync([data.ClasseId], cancellationToken) is null)
        {
            db.Set<ClasseConnue>().Add(new ClasseConnue(data.ClasseId, data.AnneeScolaireId, data.Niveau, data.Nom));
        }
    }

    public async Task HandleAsync(AnneeScolaireOuverte data, IntegrationEventContext context, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(data);
        var debuts = data.DebutsPeriodes?.ToList() ?? [data.Debut];
        if (await db.Set<AnneeConnue>().FindAsync([data.AnneeScolaireId], cancellationToken) is { } annee)
        {
            annee.DebutsPeriodes = debuts;
            return;
        }

        db.Set<AnneeConnue>().Add(new AnneeConnue(data.AnneeScolaireId, debuts));
    }

    public async Task HandleAsync(EleveInscrit data, IntegrationEventContext context, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(data);
        if (await db.Set<InscriptionConnue>().FindAsync([data.InscriptionId], cancellationToken) is null)
        {
            db.Set<InscriptionConnue>().Add(new InscriptionConnue(data.InscriptionId, data.EleveId, data.ClasseId));
        }
    }

    public async Task HandleAsync(EleveReinscrit data, IntegrationEventContext context, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(data);
        if (await db.Set<InscriptionConnue>().FindAsync([data.InscriptionId], cancellationToken) is null)
        {
            db.Set<InscriptionConnue>().Add(new InscriptionConnue(data.InscriptionId, data.EleveId, data.ClasseId));
        }
    }

    public async Task HandleAsync(EleveChangeDeClasse data, IntegrationEventContext context, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(data);
        if (await db.Set<InscriptionConnue>().FindAsync([data.InscriptionId], cancellationToken) is { } inscription)
        {
            inscription.Classe = data.NouvelleClasseId;
        }
    }

    public async Task HandleAsync(TuteurRattache data, IntegrationEventContext context, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(data);
        if (await db.Set<LienTuteur>().FindAsync([data.EleveId, data.TuteurId], cancellationToken) is null)
        {
            db.Set<LienTuteur>().Add(new LienTuteur(data.EleveId, data.TuteurId));
        }
    }

    public async Task HandleAsync(TuteurDetache data, IntegrationEventContext context, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(data);
        if (await db.Set<LienTuteur>().FindAsync([data.EleveId, data.TuteurId], cancellationToken) is { } lien)
        {
            db.Set<LienTuteur>().Remove(lien);
        }
    }

    public async Task HandleAsync(EcoleCreee data, IntegrationEventContext context, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(data);
        if (await db.Set<EcoleConnue>().FindAsync([data.EcoleId], cancellationToken) is null)
        {
            db.Set<EcoleConnue>().Add(new EcoleConnue(data.EcoleId, data.Nom));
        }
    }
}
