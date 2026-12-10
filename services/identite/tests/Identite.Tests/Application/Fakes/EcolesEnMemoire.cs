using BuildingBlocks.Domain;
using BuildingBlocks.Testing;
using Identite.Application.Abstractions;
using Identite.Domain.Tenants;

namespace Identite.Tests.Application.Fakes;

public sealed class EcolesEnMemoire(UniteDeTravailEnMemoire uniteDeTravail) : DepotEnMemoire<Ecole, EcoleId>(uniteDeTravail), IEcoleRepository;
