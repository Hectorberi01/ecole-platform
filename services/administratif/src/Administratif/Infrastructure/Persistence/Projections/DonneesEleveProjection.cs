using BuildingBlocks.Application.Abstractions;
using Scolarite.Contracts.V1;

namespace Administratif.Infrastructure.Persistence.Projections;

/// <summary>Alimente les données des élèves ; l'inbox enregistre.</summary>
internal sealed class DonneesEleveProjection(AdministratifDbContext db) :
    IIntegrationEventHandler<EleveCree>,
    IIntegrationEventHandler<EtatCivilCorrige>,
    IIntegrationEventHandler<InscriptionDemandee>,
    IIntegrationEventHandler<EleveChangeDeClasse>,
    IIntegrationEventHandler<ClasseCreee>
{
    public async Task HandleAsync(EleveCree data, IntegrationEventContext context, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(data);
        var eleve = await EleveAsync(data.EleveId, cancellationToken);
        eleve.Matricule = data.Matricule;
        eleve.Nom = data.Nom;
        eleve.Prenoms = data.Prenoms;
    }

    public async Task HandleAsync(EtatCivilCorrige data, IntegrationEventContext context, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(data);
        var eleve = await EleveAsync(data.EleveId, cancellationToken);
        eleve.Nom = data.Nom;
        eleve.Prenoms = data.Prenoms;
    }

    public async Task HandleAsync(InscriptionDemandee data, IntegrationEventContext context, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(data);
        (await EleveAsync(data.EleveId, cancellationToken)).Classe = data.ClasseId;
    }

    public async Task HandleAsync(EleveChangeDeClasse data, IntegrationEventContext context, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(data);
        (await EleveAsync(data.EleveId, cancellationToken)).Classe = data.NouvelleClasseId;
    }

    public async Task HandleAsync(ClasseCreee data, IntegrationEventContext context, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(data);
        if (await db.Set<ClasseConnue>().FindAsync([data.ClasseId], cancellationToken) is null)
        {
            db.Set<ClasseConnue>().Add(new ClasseConnue(data.ClasseId, data.Nom));
        }
    }

    private async Task<EleveConnu> EleveAsync(Guid id, CancellationToken cancellationToken)
    {
        var eleve = await db.Set<EleveConnu>().FindAsync([id], cancellationToken);
        if (eleve is null)
        {
            eleve = new EleveConnu(id);
            db.Set<EleveConnu>().Add(eleve);
        }

        return eleve;
    }
}
