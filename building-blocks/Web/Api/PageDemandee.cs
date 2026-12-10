using BuildingBlocks.Application.Lecture;

namespace BuildingBlocks.Web.Api;

/// <summary>?page=&amp;taille= : 50 par défaut, ramené entre 1 et 200.</summary>
public sealed record PageDemandee(int? Page, int? Taille)
{
    public Pagination Pagination => new(Math.Max(Page ?? 1, 1), Math.Clamp(Taille ?? Pagination.TailleParDefaut, 1, Pagination.TailleMaximale));
}
