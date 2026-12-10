using BuildingBlocks.Testing;
using Plateforme.Tests.Application.Fakes;

namespace Plateforme.Tests.Api;

public sealed class PlateformeApi() : ApiDeTest<AssemblyMarker>(PlateformeDeTest.Ports, PlateformeDeTest.Maintenant);
