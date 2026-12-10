using BuildingBlocks.Testing;
using Finance.Tests.Application.Fakes;

namespace Finance.Tests.Api;

public sealed class FinanceApi() : ApiDeTest<AssemblyMarker>(FinanceDeTest.Ports, FinanceDeTest.Maintenant);
