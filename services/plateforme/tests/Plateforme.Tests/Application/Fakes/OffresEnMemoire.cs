using BuildingBlocks.Testing;
using Plateforme.Application.Abstractions;
using Plateforme.Domain.Abonnements;

namespace Plateforme.Tests.Application.Fakes;

public sealed class OffresEnMemoire(UniteDeTravailEnMemoire u) : DepotEnMemoire<Offre, OffreId>(u), IOffreRepository;
