using BuildingBlocks.Testing;
using VieScolaire.Application.Abstractions;
using VieScolaire.Domain.Discipline;

namespace VieScolaire.Tests.Application.Fakes;

public sealed class SanctionsEnMemoire(UniteDeTravailEnMemoire u) : DepotEnMemoire<Sanction, SanctionId>(u), ISanctionRepository;
