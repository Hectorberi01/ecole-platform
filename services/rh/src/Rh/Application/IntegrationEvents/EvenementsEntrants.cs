using BuildingBlocks.Application.Abstractions;
using BuildingBlocks.Application.Messaging;
using Rh.Application.Temps.Commands.AjouterSeanceEffectuee;
using VieScolaire.Contracts.V1;

namespace Rh.Application.IntegrationEvents;

/// <summary>Séance faite (appel validé) : une ligne d'heures pour l'enseignant (EnseignantId = EmployeId).</summary>
internal sealed class EvenementsEntrants(ISender sender) : IIntegrationEventHandler<SeanceEffectuee>
{
    public async Task HandleAsync(SeanceEffectuee data, IntegrationEventContext context, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(data);
        var commande = new AjouterSeanceEffectueeCommand(data.EnseignantId, data.SeanceId, data.Date, data.ClasseId, data.DureeMinutes);
        (await sender.Send(commande, cancellationToken)).LeverSiEchec(nameof(SeanceEffectuee));
    }
}
