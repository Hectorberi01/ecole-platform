using BuildingBlocks.Testing;
using VieScolaire.Tests.Application.Fakes;

namespace VieScolaire.Tests.Api;

public sealed class VieScolaireApi() : ApiDeTest<AssemblyMarker>(VieScolaireDeTest.Ports, VieScolaireDeTest.Maintenant);
