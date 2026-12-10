using BuildingBlocks.Testing;
using VieScolaire.Application.Abstractions;
using VieScolaire.Domain.CahierDeTextes;

namespace VieScolaire.Tests.Application.Fakes;

public sealed class CahierEnMemoire(UniteDeTravailEnMemoire u) : DepotEnMemoire<EntreeCahierDeTextes, EntreeCahierDeTextesId>(u), ICahierDeTextesRepository;
