using BuildingBlocks.Testing;
using Scolarite.Application.Abstractions;
using Scolarite.Domain.Referentiel;

namespace Scolarite.Tests.Application.Fakes;

public sealed class ClassesEnMemoire(UniteDeTravailEnMemoire u) : DepotEnMemoire<Classe, ClasseId>(u), IClasseRepository;
