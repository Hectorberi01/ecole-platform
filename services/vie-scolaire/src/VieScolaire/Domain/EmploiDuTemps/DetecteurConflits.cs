namespace VieScolaire.Domain.EmploiDuTemps;

/// <summary>Service de domaine (VS-04) : un enseignant ou une salle ne sont pas réservés deux fois au même moment, toutes classes confondues.</summary>
public static class DetecteurConflits
{
    public static IReadOnlyCollection<Conflit> Detecter(EmploiDuTemps emploiDuTemps, IEnumerable<EmploiDuTemps> autres)
    {
        ArgumentNullException.ThrowIfNull(emploiDuTemps);
        ArgumentNullException.ThrowIfNull(autres);
        var conflits = new List<Conflit>();
        var ailleurs = autres.Where(a => a.Id != emploiDuTemps.Id && a.TenantId == emploiDuTemps.TenantId && a.AnneeScolaire == emploiDuTemps.AnneeScolaire).ToList();
        foreach (var creneau in emploiDuTemps.Creneaux)
        {
            foreach (var autre in ailleurs)
            {
                foreach (var occupe in autre.Creneaux.Where(c => c.Chevauche(creneau.Jour, creneau.Horaire)))
                {
                    if (occupe.Enseignant == creneau.Enseignant)
                    {
                        conflits.Add(new Conflit(creneau.Id, "Enseignant", autre.Classe));
                    }

                    if (creneau.Salle is not null && occupe.Salle == creneau.Salle)
                    {
                        conflits.Add(new Conflit(creneau.Id, $"Salle {creneau.Salle.Nom}", autre.Classe));
                    }
                }
            }
        }

        return conflits;
    }
}
