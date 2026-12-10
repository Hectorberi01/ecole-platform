using BuildingBlocks.Testing;
using Communication.Application.Abstractions;
using Communication.Domain.Annonces;

namespace Communication.Tests.Application.Fakes;

public sealed class RendezVousEnMemoire(UniteDeTravailEnMemoire u) : DepotEnMemoire<RendezVous, RendezVousId>(u), IRendezVousRepository;
