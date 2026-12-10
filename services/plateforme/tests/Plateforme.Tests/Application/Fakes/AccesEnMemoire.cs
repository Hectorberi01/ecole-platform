using BuildingBlocks.Testing;
using Plateforme.Application.Abstractions;
using Plateforme.Domain.Support;

namespace Plateforme.Tests.Application.Fakes;

public sealed class AccesEnMemoire(UniteDeTravailEnMemoire u) : DepotEnMemoire<AccesAssistance, AccesAssistanceId>(u), IAccesAssistanceRepository;
