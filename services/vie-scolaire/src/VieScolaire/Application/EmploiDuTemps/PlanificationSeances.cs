using BuildingBlocks.Domain;
using VieScolaire.Application.Abstractions;
using VieScolaire.Domain.EmploiDuTemps;

namespace VieScolaire.Application.EmploiDuTemps;

/// <summary>Séances d'un emploi du temps publié sur une période. Idempotente : une séance existante (classe, date, heure) n'est pas recréée.</summary>
internal sealed class PlanificationSeances(ISeanceRepository seances)
{
    public static DateOnly LundiDe(DateOnly jour) => jour.AddDays(-(((int)jour.DayOfWeek + 6) % 7));

    public async Task<int> PlanifierAsync(Domain.EmploiDuTemps.EmploiDuTemps edt, DateOnly du, DateOnly au, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(edt);
        var creees = 0;
        for (var lundi = LundiDe(du); lundi <= au; lundi = lundi.AddDays(7))
        {
            foreach (var creneau in edt.Creneaux)
            {
                var date = lundi.AddDays((int)creneau.Jour);
                if (date < du || date > au || await seances.ExisteAsync(edt.Classe, date, creneau.Horaire.Debut, cancellationToken))
                {
                    continue;
                }

                seances.Add(Seance.Planifier(new EcoleId(edt.TenantId), edt.Classe, date, creneau.Horaire, creneau.Matiere, creneau.Enseignant));
                creees++;
            }
        }

        return creees;
    }
}
