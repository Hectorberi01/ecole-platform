using BuildingBlocks.Testing;
using Finance.Application.Abstractions;
using Finance.Domain.Depenses;

namespace Finance.Tests.Application.Fakes;

public sealed class DepensesEnMemoire(UniteDeTravailEnMemoire u) : DepotEnMemoire<Depense, DepenseId>(u), IDepenseRepository;
