using BuildingBlocks.Testing;
using VieScolaire.Application.Abstractions;
using VieScolaire.Domain.Discipline;

namespace VieScolaire.Tests.Application.Fakes;

public sealed class IncidentsEnMemoire(UniteDeTravailEnMemoire u) : DepotEnMemoire<Incident, IncidentId>(u), IIncidentRepository;
